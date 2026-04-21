import React, { useEffect, useState } from 'react';
import {
  Modal, View, Text, TouchableOpacity, StyleSheet,
} from 'react-native';
import { useNavigation } from '@react-navigation/native';
import AsyncStorage from '@react-native-async-storage/async-storage';

interface ScanPickerModalProps {
  visible: boolean;
  onClose: () => void;
}

const ScanPickerModal = ({ visible, onClose }: ScanPickerModalProps) => {
  const navigation = useNavigation<any>();
  const [menuAccess, setMenuAccess] = useState<any[]>([]);

  useEffect(() => {
    if (visible) {
      AsyncStorage.getItem('cachedMenuAccess').then(val => {
        if (val) { try { setMenuAccess(JSON.parse(val)); } catch { } }
      });
    }
  }, [visible]);

  const isMenuVisible = (key: string) => {
    if (menuAccess.length === 0) return true; // default show all until loaded
    const item = menuAccess.find((a: any) => a.menuKey === key || a.MenuKey === key);
    if (!item) return false;
    return !!(item.isVisible || item.IsVisible);
  };

  const navigate = (mode: string) => {
    onClose();
    navigation.navigate('PrsDrsScan', { mode });
  };

  const options = [
    { key: 'scan_prs',   mode: 'PRS',   label: 'PRS',   sub: 'Pick-up',       emoji: '📦', color: '#7C3AED', bg: '#F5F3FF' },
    { key: 'scan_drs',   mode: 'DRS',   label: 'DRS',   sub: 'Delivery',      emoji: '🚚', color: '#10B981', bg: '#ECFDF5' },
    { key: 'scan_ls',    mode: 'LS',    label: 'LS',    sub: 'Loading Sheet',  emoji: '📑', color: '#3B82F6', bg: '#EFF6FF' },
    { key: 'scan_stock', mode: 'STOCK', label: 'Stock', sub: 'Godown Audit',   emoji: '🏢', color: '#F59E0B', bg: '#FFFBEB' },
  ].filter(o => isMenuVisible(o.key));

  return (
    <Modal visible={visible} transparent animationType="fade" onRequestClose={onClose}>
      <TouchableOpacity style={styles.overlay} activeOpacity={1} onPress={onClose}>
        <View style={styles.sheet}>
          <View style={styles.header}>
            <Text style={styles.title}>Choose Scanning Module</Text>
            <TouchableOpacity onPress={onClose} style={styles.closeBtn}>
              <Text style={styles.closeBtnText}>×</Text>
            </TouchableOpacity>
          </View>
          <View style={styles.grid}>
            {options.map(opt => (
              <TouchableOpacity
                key={opt.key}
                style={[styles.card, { borderColor: opt.color }]}
                onPress={() => navigate(opt.mode)}
              >
                <View style={[styles.iconBg, { backgroundColor: opt.bg }]}>
                  <Text style={{ fontSize: 32 }}>{opt.emoji}</Text>
                </View>
                <Text style={styles.cardTitle}>{opt.label}</Text>
                <Text style={styles.cardSub}>{opt.sub}</Text>
              </TouchableOpacity>
            ))}
          </View>
        </View>
      </TouchableOpacity>
    </Modal>
  );
};

const styles = StyleSheet.create({
  overlay: { flex: 1, backgroundColor: 'rgba(0,0,0,0.5)', justifyContent: 'flex-end' },
  sheet: { backgroundColor: '#fff', borderTopLeftRadius: 32, borderTopRightRadius: 32, padding: 24, paddingBottom: 40 },
  header: { flexDirection: 'row', justifyContent: 'space-between', alignItems: 'center', marginBottom: 20 },
  title: { fontSize: 16, fontWeight: '700', color: '#1e293b' },
  closeBtn: { width: 32, height: 32, borderRadius: 16, backgroundColor: '#f1f5f9', alignItems: 'center', justifyContent: 'center' },
  closeBtnText: { fontSize: 22, color: '#64748b', lineHeight: 28 },
  grid: { flexDirection: 'row', flexWrap: 'wrap', gap: 12, justifyContent: 'space-between' },
  card: { width: '47%', borderWidth: 1.5, borderRadius: 16, padding: 16, alignItems: 'center', backgroundColor: '#fff' },
  iconBg: { width: 60, height: 60, borderRadius: 16, alignItems: 'center', justifyContent: 'center', marginBottom: 10 },
  cardTitle: { fontSize: 15, fontWeight: '700', color: '#1e293b' },
  cardSub: { fontSize: 11, color: '#64748b', marginTop: 2 },
});

export default ScanPickerModal;
