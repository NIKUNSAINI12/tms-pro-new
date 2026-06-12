import React, { useState, useRef, useEffect } from 'react';
import {
    View, Text, TouchableOpacity, StyleSheet, Animated,
    Vibration, PanResponder, Dimensions, AppState, AppStateStatus,
    Platform, DeviceEventEmitter, PixelRatio, Alert,
} from 'react-native';
import { useActiveNav } from '../context/ActiveNavContext';
import ReactNativeFloatingBubble from '@zaininijar/react-native-floating-bubble';
import notifee, { AndroidImportance, EventType, AndroidStyle } from '@notifee/react-native';
import { session } from '../screens/LoginScreen';
import PermissionGuideModal from './PermissionGuideModal';

const { width, height } = Dimensions.get('window');

// ─── In-App Draggable FAB (renders only while app is active/foreground) ────────
const DraggableFAB = ({ onPress, onDismiss }: { onPress: () => void; onDismiss: () => void }) => {
    const BUBBLE_SIZE = 62;
    const INIT_X = width - BUBBLE_SIZE - 12;
    const INIT_Y = height * 0.65;
    const CLOSE_ZONE_Y_THRESH = height - 130;

    const pan = useRef(new Animated.ValueXY({ x: INIT_X, y: INIT_Y })).current;
    const [isDragging, setIsDragging] = useState(false);
    const [isNearClose, setIsNearClose] = useState(false);
    const scaleAnim = useRef(new Animated.Value(1)).current;
    const closeTargetScale = useRef(new Animated.Value(0)).current;
    const hasDragged = useRef(false);

    const panResponder = useRef(
        PanResponder.create({
            onStartShouldSetPanResponder: () => true,
            onMoveShouldSetPanResponder: () => true,
            onPanResponderGrant: () => {
                pan.setOffset({
                    x: (pan.x as any)._value,
                    y: (pan.y as any)._value,
                });
                pan.setValue({ x: 0, y: 0 });
                hasDragged.current = false;
                setIsDragging(true);
                Animated.spring(scaleAnim, { toValue: 1.15, useNativeDriver: false }).start();
                Animated.spring(closeTargetScale, { toValue: 1, useNativeDriver: false }).start();
            },
            onPanResponderMove: (evt, gesture) => {
                pan.x.setValue(gesture.dx);
                pan.y.setValue(gesture.dy);
                if (Math.abs(gesture.dx) > 5 || Math.abs(gesture.dy) > 5) {
                    hasDragged.current = true;
                }
                const near =
                    gesture.moveY > CLOSE_ZONE_Y_THRESH &&
                    Math.abs(gesture.moveX - width / 2) < 70;
                if (near !== isNearClose) {
                    setIsNearClose(near);
                    if (near) Vibration.vibrate(30);
                }
            },
            onPanResponderRelease: (evt, gesture) => {
                pan.flattenOffset();
                setIsDragging(false);

                Animated.spring(scaleAnim, { toValue: 1, useNativeDriver: false }).start();
                Animated.spring(closeTargetScale, { toValue: 0, useNativeDriver: false }).start();

                const droppedInClose =
                    gesture.moveY > CLOSE_ZONE_Y_THRESH &&
                    Math.abs(gesture.moveX - width / 2) < 70;

                if (droppedInClose || isNearClose) {
                    setIsNearClose(false);
                    Vibration.vibrate([0, 80, 50, 100]);
                    onDismiss();
                    return;
                }

                setIsNearClose(false);

                if (!hasDragged.current) {
                    onPress();
                } else {
                    const currentX = (pan.x as any)._value;
                    const snapX = currentX + BUBBLE_SIZE / 2 > width / 2 ? width - BUBBLE_SIZE - 12 : 12;
                    Animated.spring(pan, {
                        toValue: { x: snapX, y: (pan.y as any)._value },
                        useNativeDriver: false,
                        friction: 7,
                        tension: 40,
                    }).start();
                }
            },
        })
    ).current;

    return (
        <>
            {/* Close zone — appears while dragging */}
            {isDragging && (
                <View style={styles.closeZoneWrapper} pointerEvents="none">
                    <Animated.View
                        style={[
                            styles.closeZoneCircle,
                            {
                                transform: [{ scale: closeTargetScale }],
                                backgroundColor: isNearClose ? '#E74C3C' : 'rgba(255,255,255,0.18)',
                                borderColor: isNearClose ? '#fff' : 'rgba(255,255,255,0.5)',
                            },
                        ]}
                    >
                        <Text style={styles.closeZoneIcon}>✕</Text>
                    </Animated.View>
                    <Text style={styles.closeZoneLabel}>
                        {isNearClose ? 'Release to dismiss' : 'Drag here to dismiss'}
                    </Text>
                </View>
            )}

            {/* The draggable bubble */}
            <Animated.View
                style={[
                    styles.fabWrapper,
                    {
                        transform: [
                            { translateX: pan.x },
                            { translateY: pan.y },
                            { scale: scaleAnim },
                        ],
                    },
                ]}
                {...panResponder.panHandlers}
            >
                <View style={[styles.fabBody, isNearClose && styles.fabBodyDanger]}>
                    <Text style={styles.fabIcon}>🧭</Text>
                </View>
            </Animated.View>
        </>
    );
};

// ─── Main Global Trip UI ──────────────────────────────────────────────────────
export const GlobalActiveTripUI = () => {
    const { 
        activeTrip, navigateToDestination, stopTrip,
        hasOverlayPermission, isPermissionGuideVisible, setIsPermissionGuideVisible
    } = useActiveNav();
    // 'active' = foreground, 'background'/'inactive' = app was minimized
    const [appState, setAppState] = useState<AppStateStatus>(AppState.currentState);

    // Track app state changes
    useEffect(() => {
        const sub = AppState.addEventListener('change', (nextState) => {
            setAppState(nextState);
        });
        return () => sub.remove();
    }, []);

    // Stable ref for bubble size
    const bubbleSizePx = useRef(Math.round(PixelRatio.getPixelSizeForLayoutSize(62))).current;

    const showNativeBubble = async () => {
        if (Platform.OS !== 'android') return;
        try {
            // Always attempt to show — let the OS decide if permission is granted.
            // Do NOT gate on the React state (hasOverlayPermission) which can be stale.
            const already = await ReactNativeFloatingBubble.isVisible();
            if (already) return;
            ReactNativeFloatingBubble.show({
                text: '🧭',
                size: bubbleSizePx,
                textSize: 28,
                backgroundColor: '#2980B9',
                textColor: '#FFFFFF',
            }).catch(() => {});
        } catch (_) {}
    };

    // ── Show native bubble on background transitions AND immediately when trip starts
    useEffect(() => {
        if (!activeTrip || Platform.OS !== 'android') return;

        // Show immediately (e.g. user just pressed Navigate and Maps is about to open)
        showNativeBubble();

        const sub = AppState.addEventListener('change', (next) => {
            if (next !== 'active') {
                showNativeBubble();
            } else {
                // App returned to foreground — hide native bubble, in-app FAB takes over
                ReactNativeFloatingBubble.hide().catch(() => {});
            }
        });
        return () => sub.remove();
    }, [activeTrip?.docketId, bubbleSizePx]);

    // ── Navigation handler (used by in-app FAB)
    // Always navigate — permission guide is shown as informational, not a blocker.
    const handleNavigate = () => {
        if (Platform.OS === 'android' && !hasOverlayPermission) {
            // Show guide non-blocking (user can still navigate)
            setIsPermissionGuideVisible(true);
        }
        navigateToDestination();
    };

    // ── Listen for native bubble events (tap / long-press dismiss)
    useEffect(() => {
        if (!activeTrip || Platform.OS !== 'android') return;
        const pressSub = DeviceEventEmitter.addListener('floating-bubble-press', () => {
            navigateToDestination();
        });
        const dismissSub = DeviceEventEmitter.addListener('floating-bubble-dismiss', () => {
            const uid = session.userId;
            if (uid) stopTrip(uid);
            notifee.cancelNotification('active_trip_notif').catch(() => {});
        });
        return () => { pressSub.remove(); dismissSub.remove(); };
    }, [activeTrip?.docketId]);

    // Hide native bubble when trip ends
    useEffect(() => {
        if (!activeTrip && Platform.OS === 'android') {
            ReactNativeFloatingBubble.hide().catch(() => {});
        }
    }, [activeTrip]);

    // Persistent notification (keeps trip info visible in notification bar even when backgrounded)
    useEffect(() => {
        if (!activeTrip) {
            notifee.cancelNotification('active_trip_notif').catch(() => {});
            return;
        }

        const showNotif = async () => {
            await notifee.requestPermission();
            const channelId = await notifee.createChannel({
                id: 'trip_navigation',
                name: 'Trip Navigation',
                importance: AndroidImportance.HIGH,
            });

            const completed = activeTrip.completedStops ?? 0;
            const total = activeTrip.totalStops ?? 0;
            const hasTimeline = activeTrip.completedStops !== undefined && activeTrip.totalStops !== undefined;
            const notifTitle = hasTimeline ? '🧭 Auto-Optimized Route Progress' : '🚀 Active Navigation';
            const notifBody = hasTimeline 
                ? `Stop ${completed + 1} of ${total} | Next: ${activeTrip.docketNo} (${activeTrip.city || ''})`
                : `DRS: ${activeTrip.drsNo} | Docket: ${activeTrip.docketNo}`;

            await notifee.displayNotification({
                id: 'active_trip_notif',
                title: notifTitle,
                body: notifBody,
                subtitle: hasTimeline ? 'Stops sequenced by distance' : undefined,
                android: {
                    channelId,
                    ongoing: true,      // Cannot be dismissed by swipe
                    autoCancel: false,  // Stays until we cancel it
                    smallIcon: 'ic_launcher',
                    style: hasTimeline ? {
                        type: AndroidStyle.BIGTEXT,
                        text: `${notifBody}\n\nStops are sequenced by distance. Deliver the top active stop to unlock the next destination.`
                    } : undefined,
                    pressAction: { id: 'default' },
                    // NOTE: asForegroundService removed — it was interfering with Maps focus
                    actions: [
                        { title: '📍 Navigate Now', pressAction: { id: 'navigate' } },
                        { title: '❌ Exit Navigation', pressAction: { id: 'exit' } }
                    ],
                },
            });
        };

        showNotif().catch(() => {});
    }, [activeTrip?.docketId, activeTrip?.completedStops]);

    // Handle notification action taps
    useEffect(() => {
        const sub = notifee.onForegroundEvent(({ type, detail }) => {
            if (type === EventType.ACTION_PRESS) {
                if (detail.pressAction?.id === 'navigate') {
                    navigateToDestination();
                } else if (detail.pressAction?.id === 'exit') {
                    handleDismiss();
                }
            }
        });
        return () => sub();
    }, [navigateToDestination]);


    if (!activeTrip) return null;

    const handleDismiss = () => {
        const uid = session.userId;
        if (uid) stopTrip(uid);
        ReactNativeFloatingBubble.hide().catch(() => {});
        notifee.cancelNotification('active_trip_notif').catch(() => {});
    };

    // In-app FAB always renders when trip is active (native bubble handles background)
    return (
        <>
            <DraggableFAB onPress={handleNavigate} onDismiss={handleDismiss} />
            <PermissionGuideModal 
                visible={isPermissionGuideVisible} 
                onClose={() => setIsPermissionGuideVisible(false)} 
            />
        </>
    );
};

// ─── Trip Bar for use inside screens ─────────────────────────────────────────
export const HighlightedTripBar = () => {
    const { 
        activeTrip, navigateToDestination, 
        hasOverlayPermission, isPermissionGuideVisible, setIsPermissionGuideVisible 
    } = useActiveNav();

    if (!activeTrip) return null;

    const handlePress = () => {
        if (Platform.OS === 'android' && !hasOverlayPermission) {
            // Show guide non-blocking
            setIsPermissionGuideVisible(true);
        }
        navigateToDestination();
    };

    return (
        <>
            <TouchableOpacity style={barStyles.bar} onPress={handlePress} activeOpacity={0.8}>
            <View style={barStyles.content}>
                <View style={barStyles.dot} />
                <Text style={barStyles.text}>
                    <Text style={barStyles.bold}>{activeTrip.drsNo}</Text>
                    {' → '}
                    <Text style={barStyles.bold}>{activeTrip.docketNo}</Text>
                </Text>
            </View>
            <View style={barStyles.btn}>
                <Text style={barStyles.btnText}>Navigate Now</Text>
            </View>
        </TouchableOpacity>
        <PermissionGuideModal 
            visible={isPermissionGuideVisible} 
            onClose={() => setIsPermissionGuideVisible(false)} 
        />
        </>
    );
};

// ─── Styles ───────────────────────────────────────────────────────────────────
const styles = StyleSheet.create({
    fabWrapper: {
        position: 'absolute',
        top: 0,
        left: 0,
        zIndex: 100000,
        elevation: 99,
    },
    fabBody: {
        width: 62,
        height: 62,
        borderRadius: 31,
        backgroundColor: '#2980B9',
        justifyContent: 'center',
        alignItems: 'center',
        elevation: 12,
        shadowColor: '#000',
        shadowOffset: { width: 0, height: 4 },
        shadowOpacity: 0.35,
        shadowRadius: 6,
        borderWidth: 2.5,
        borderColor: '#fff',
    },
    fabBodyDanger: {
        backgroundColor: '#E74C3C',
        opacity: 0.7,
    },
    fabIcon: { fontSize: 28 },
    closeZoneWrapper: {
        position: 'absolute',
        bottom: 30,
        left: 0,
        right: 0,
        alignItems: 'center',
        zIndex: 99999,
        elevation: 98,
    },
    closeZoneCircle: {
        width: 72,
        height: 72,
        borderRadius: 36,
        borderWidth: 2,
        justifyContent: 'center',
        alignItems: 'center',
    },
    closeZoneIcon: { color: '#fff', fontSize: 26, fontWeight: 'bold' },
    closeZoneLabel: {
        color: 'rgba(255,255,255,0.8)',
        fontSize: 11,
        marginTop: 6,
        fontWeight: '600',
    },
});

const barStyles = StyleSheet.create({
    bar: {
        backgroundColor: '#2980B9',
        marginHorizontal: 16,
        marginTop: 10,
        marginBottom: 5,
        borderRadius: 10,
        padding: 10,
        elevation: 4,
        flexDirection: 'row',
        alignItems: 'center',
        justifyContent: 'space-between',
    },
    content: { flexDirection: 'row', alignItems: 'center', flex: 1 },
    dot: { width: 8, height: 8, borderRadius: 4, backgroundColor: '#F1C40F', marginRight: 10 },
    text: { fontSize: 13, color: '#fff' },
    bold: { fontWeight: 'bold' },
    btn: {
        backgroundColor: 'rgba(255,255,255,0.2)',
        paddingHorizontal: 10,
        paddingVertical: 4,
        borderRadius: 5,
    },
    btnText: { fontSize: 11, color: '#fff', fontWeight: '700' },
});
