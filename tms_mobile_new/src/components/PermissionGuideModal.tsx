import React, { useState } from 'react';
import {
    View, Text, TouchableOpacity, StyleSheet, Modal,
    Platform, Linking, ScrollView, ActivityIndicator
} from 'react-native';
import Icon from 'react-native-vector-icons/MaterialIcons';
import ReactNativeFloatingBubble from '@zaininijar/react-native-floating-bubble';

interface Props {
    visible: boolean;
    onClose: () => void;
}

const PermissionGuideModal: React.FC<Props> = ({ visible, onClose }) => {
    const [checking, setChecking] = useState(false);
    const [status, setStatus] = useState<'idle' | 'granted' | 'denied'>('idle');

    if (Platform.OS !== 'android') return null;

    const handleOpenAppInfo = () => {
        Linking.openSettings();
    };

    const handleOpenOverlaySettings = async () => {
        try {
            await ReactNativeFloatingBubble.requestOverlayPermission();
        } catch (e) {
            console.warn(e);
        }
    };

    const handleRecheck = async () => {
        setChecking(true);
        setStatus('idle');
        try {
            const has = await ReactNativeFloatingBubble.hasOverlayPermission();
            if (has) {
                setStatus('granted');
                // Auto-close after brief success flash
                setTimeout(() => {
                    onClose();
                }, 800);
            } else {
                setStatus('denied');
            }
        } catch (e) {
            setStatus('denied');
        } finally {
            setChecking(false);
        }
    };

    return (
        <Modal
            visible={visible}
            animationType="slide"
            transparent={true}
            onRequestClose={onClose}
        >
            <View style={styles.overlay}>
                <View style={styles.container}>
                    {/* Header */}
                    <View style={styles.header}>
                        <View style={styles.iconCircle}>
                            <Icon name="security" size={28} color="#E67E22" />
                        </View>
                        <Text style={styles.title}>One-Time Setup Required</Text>
                        <Text style={styles.subtitle}>
                            Enable floating bubble for background navigation
                        </Text>
                    </View>

                    {/* Info Banner */}
                    <View style={styles.infoBanner}>
                        <Icon name="info" size={16} color="#2980B9" />
                        <Text style={styles.infoBannerText}>
                            Navigation to Maps has already started. Complete this to get the floating bubble when you switch apps.
                        </Text>
                    </View>

                    <ScrollView style={styles.content} showsVerticalScrollIndicator={false}>
                        <Text style={styles.description}>
                            Android 13+ requires a special step for sideloaded apps.{'\n'}
                            If{' '}<Text style={styles.bold}>Display over other apps</Text>{' '}is greyed out, follow these steps:
                        </Text>

                        <View style={styles.step}>
                            <View style={styles.stepNumber}><Text style={styles.stepNumberText}>1</Text></View>
                            <View style={styles.stepTextContent}>
                                <Text style={styles.stepTitle}>Open App Info</Text>
                                <Text style={styles.stepDesc}>
                                    Tap <Text style={styles.link} onPress={handleOpenAppInfo}>Open App Settings</Text> below.
                                </Text>
                            </View>
                        </View>

                        <View style={styles.step}>
                            <View style={styles.stepNumber}><Text style={styles.stepNumberText}>2</Text></View>
                            <View style={styles.stepTextContent}>
                                <Text style={styles.stepTitle}>Tap ⋮ (three dots) → Allow restricted settings</Text>
                                <Text style={styles.stepDesc}>
                                    Confirm with your PIN or fingerprint.
                                </Text>
                            </View>
                        </View>

                        <View style={styles.step}>
                            <View style={styles.stepNumber}><Text style={styles.stepNumberText}>3</Text></View>
                            <View style={styles.stepTextContent}>
                                <Text style={styles.stepTitle}>Grant Overlay Permission</Text>
                                <Text style={styles.stepDesc}>
                                    Come back here and tap{' '}
                                    <Text style={styles.bold}>"Grant Overlay"</Text>, then enable the toggle.
                                </Text>
                            </View>
                        </View>

                        <View style={styles.step}>
                            <View style={styles.stepNumber}><Text style={styles.stepNumberText}>4</Text></View>
                            <View style={styles.stepTextContent}>
                                <Text style={styles.stepTitle}>Come back & confirm</Text>
                                <Text style={styles.stepDesc}>
                                    Return to this app and tap{' '}
                                    <Text style={styles.bold}>"I've Granted It"</Text>{' '}to finish.
                                </Text>
                            </View>
                        </View>
                    </ScrollView>

                    {/* Status Indicator */}
                    {status === 'granted' && (
                        <View style={styles.statusSuccess}>
                            <Icon name="check-circle" size={18} color="#27AE60" />
                            <Text style={styles.statusSuccessText}>Permission granted! Closing…</Text>
                        </View>
                    )}
                    {status === 'denied' && (
                        <View style={styles.statusFail}>
                            <Icon name="error-outline" size={18} color="#E74C3C" />
                            <Text style={styles.statusFailText}>Permission not detected yet. Please follow the steps above.</Text>
                        </View>
                    )}

                    {/* Action Buttons */}
                    <View style={styles.footer}>
                        <View style={styles.rowBtns}>
                            <TouchableOpacity
                                style={[styles.button, styles.secondaryButton, { flex: 1 }]}
                                onPress={handleOpenAppInfo}
                            >
                                <Icon name="settings" size={16} color="#2C3E50" style={{ marginRight: 6 }} />
                                <Text style={styles.secondaryButtonText}>App Settings</Text>
                            </TouchableOpacity>

                            <TouchableOpacity
                                style={[styles.button, styles.orangeButton, { flex: 1 }]}
                                onPress={handleOpenOverlaySettings}
                            >
                                <Icon name="layers" size={16} color="#fff" style={{ marginRight: 6 }} />
                                <Text style={styles.primaryButtonText}>Grant Overlay</Text>
                            </TouchableOpacity>
                        </View>

                        <TouchableOpacity
                            style={[styles.button, styles.primaryButton, checking && styles.disabledButton]}
                            onPress={handleRecheck}
                            disabled={checking}
                        >
                            {checking ? (
                                <ActivityIndicator size="small" color="#fff" />
                            ) : (
                                <>
                                    <Icon name="check-circle" size={16} color="#fff" style={{ marginRight: 6 }} />
                                    <Text style={styles.primaryButtonText}>I've Granted It — Check Now</Text>
                                </>
                            )}
                        </TouchableOpacity>

                        <TouchableOpacity style={styles.skipButton} onPress={onClose}>
                            <Text style={styles.skipButtonText}>Skip for now (navigation already working)</Text>
                        </TouchableOpacity>
                    </View>
                </View>
            </View>
        </Modal>
    );
};

const styles = StyleSheet.create({
    overlay: {
        flex: 1,
        backgroundColor: 'rgba(0,0,0,0.65)',
        justifyContent: 'flex-end',
        padding: 0,
    },
    container: {
        width: '100%',
        backgroundColor: '#fff',
        borderTopLeftRadius: 24,
        borderTopRightRadius: 24,
        padding: 24,
        paddingBottom: 32,
        maxHeight: '92%',
        elevation: 20,
    },
    header: {
        alignItems: 'center',
        marginBottom: 14,
    },
    iconCircle: {
        width: 56,
        height: 56,
        borderRadius: 28,
        backgroundColor: '#FCF3CF',
        justifyContent: 'center',
        alignItems: 'center',
        marginBottom: 10,
    },
    title: {
        fontSize: 19,
        fontWeight: 'bold',
        color: '#2C3E50',
        textAlign: 'center',
    },
    subtitle: {
        fontSize: 12,
        color: '#7F8C8D',
        marginTop: 4,
        textAlign: 'center',
    },
    infoBanner: {
        flexDirection: 'row',
        backgroundColor: '#EBF5FB',
        borderRadius: 10,
        padding: 10,
        marginBottom: 14,
        alignItems: 'flex-start',
        gap: 8,
    },
    infoBannerText: {
        flex: 1,
        fontSize: 12,
        color: '#2471A3',
        lineHeight: 17,
    },
    content: {
        marginBottom: 12,
        maxHeight: 260,
    },
    description: {
        fontSize: 13,
        color: '#34495E',
        lineHeight: 20,
        marginBottom: 16,
    },
    bold: {
        fontWeight: 'bold',
        color: '#2C3E50',
    },
    step: {
        flexDirection: 'row',
        marginBottom: 14,
    },
    stepNumber: {
        width: 22,
        height: 22,
        borderRadius: 11,
        backgroundColor: '#2980B9',
        justifyContent: 'center',
        alignItems: 'center',
        marginRight: 10,
        marginTop: 2,
        flexShrink: 0,
    },
    stepNumberText: {
        color: '#fff',
        fontSize: 11,
        fontWeight: 'bold',
    },
    stepTextContent: {
        flex: 1,
    },
    stepTitle: {
        fontSize: 14,
        fontWeight: '700',
        color: '#2C3E50',
        marginBottom: 2,
    },
    stepDesc: {
        fontSize: 12,
        color: '#5D6D7E',
        lineHeight: 17,
    },
    link: {
        color: '#2980B9',
        textDecorationLine: 'underline',
        fontWeight: '700',
    },
    statusSuccess: {
        flexDirection: 'row',
        alignItems: 'center',
        backgroundColor: '#EAFAF1',
        borderRadius: 8,
        padding: 10,
        marginBottom: 10,
        gap: 8,
    },
    statusSuccessText: {
        color: '#27AE60',
        fontSize: 13,
        fontWeight: '600',
    },
    statusFail: {
        flexDirection: 'row',
        alignItems: 'center',
        backgroundColor: '#FDEDEC',
        borderRadius: 8,
        padding: 10,
        marginBottom: 10,
        gap: 8,
    },
    statusFailText: {
        flex: 1,
        color: '#E74C3C',
        fontSize: 12,
        fontWeight: '600',
    },
    footer: {
        gap: 10,
    },
    rowBtns: {
        flexDirection: 'row',
        gap: 10,
    },
    button: {
        height: 46,
        borderRadius: 12,
        justifyContent: 'center',
        alignItems: 'center',
        flexDirection: 'row',
    },
    primaryButton: {
        backgroundColor: '#27AE60',
    },
    orangeButton: {
        backgroundColor: '#E67E22',
    },
    disabledButton: {
        opacity: 0.6,
    },
    primaryButtonText: {
        color: '#fff',
        fontWeight: 'bold',
        fontSize: 14,
    },
    secondaryButton: {
        backgroundColor: '#F2F4F4',
        borderWidth: 1,
        borderColor: '#D5DBDB',
    },
    secondaryButtonText: {
        color: '#2C3E50',
        fontWeight: '700',
        fontSize: 14,
    },
    skipButton: {
        alignItems: 'center',
        paddingVertical: 8,
    },
    skipButtonText: {
        color: '#95A5A6',
        fontSize: 12,
        fontWeight: '500',
        textDecorationLine: 'underline',
    },
});

export default PermissionGuideModal;
