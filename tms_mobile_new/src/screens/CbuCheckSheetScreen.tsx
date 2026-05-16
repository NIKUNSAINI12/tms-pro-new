import React, { useState, useEffect, memo } from 'react';
import {
  View,
  Text,
  ScrollView,
  TextInput,
  TouchableOpacity,
  Switch,
  Alert,
  ActivityIndicator,
  KeyboardAvoidingView,
  Platform,
  LayoutAnimation,
  Image,
} from 'react-native';
import AsyncStorage from '@react-native-async-storage/async-storage';
import * as ImagePicker from 'react-native-image-picker';
import { API_BASE } from '../constants/api';
import Icon from 'react-native-vector-icons/MaterialCommunityIcons';
import { useSafeAreaInsets } from 'react-native-safe-area-context';

// --- Helper Components Moved Outside to Prevents Re-render Focus Loss ---

const SectionHeader = ({ title, icon, color, expanded, onToggle }: any) => (
  <TouchableOpacity 
    onPress={onToggle}
    activeOpacity={0.7}
    className={`flex-row items-center justify-between p-3 rounded-xl mb-1 ${expanded ? color : 'bg-gray-100'}`}
  >
    <View className="flex-row items-center">
      <Icon name={icon} size={20} color={expanded ? '#fff' : '#4b5563'} />
      <Text className={`font-bold ml-2 ${expanded ? 'text-white' : 'text-gray-600'}`}>{title}</Text>
    </View>
    <Icon name={expanded ? 'chevron-up' : 'chevron-down'} size={20} color={expanded ? '#fff' : '#4b5563'} />
  </TouchableOpacity>
);

const CheckpointRow = memo(({ label, statusField, remarkField, value, remark, onUpdate, disabled }: any) => (
  <View className="py-3 border-b border-gray-50">
    <View className="flex-row items-center justify-between mb-1">
      <Text className="text-gray-700 font-medium flex-1 mr-2">{label}</Text>
      <View className="flex-row items-center space-x-2">
        <Text className="text-[10px] uppercase font-bold text-gray-400">{value ? 'YES' : 'NO'}</Text>
        <Switch
          value={value}
          onValueChange={(val) => onUpdate(statusField, val)}
          disabled={disabled}
          trackColor={{ false: '#e2e8f0', true: '#93c5fd' }}
          thumbColor={value ? '#2563eb' : '#f8fafc'}
        />
      </View>
    </View>
    <TextInput
      className={`bg-gray-50 px-2 py-1.5 rounded border border-gray-100 text-gray-600 text-sm ${disabled ? 'opacity-80' : ''}`}
      placeholder={disabled ? "" : "Add remark..."}
      value={remark}
      editable={!disabled}
      onChangeText={(val) => onUpdate(remarkField, val)}
    />
  </View>
));



const CbuCheckSheetScreen = ({ route, navigation }: any) => {
  const { documentId, barcodeNo, readOnly = false } = route.params;
  const insets = useSafeAreaInsets();
  
  const [loading, setLoading] = useState(false);
  const [saving, setSaving] = useState(false);
  const [hasChanges, setHasChanges] = useState(false);
  const [showDatePicker, setShowDatePicker] = useState(false);
  const [dpYear, setDpYear] = useState(new Date().getFullYear().toString());
  const [dpMonth, setDpMonth] = useState('01');
  const [dpStep, setDpStep] = useState<'year'|'month'|'day'>('year');
  const [expandedSections, setExpandedSections] = useState({
    ident: true,
    cond: true,
    extra: false,
    acc: false,
    doc: false,
    photo: true
  });



  const [formData, setFormData] = useState<any>({
    modelVariant: '',
    modelColor: '',
    chassisNoMatch: false,
    chassisNoRemark: '',
    engineNoMatch: false,
    engineNoRemark: '',
    mfgDate: '',
    odometerReading: '',
    hasScratches: false,
    scratchesRemark: '',
    hasDents: false,
    dentsRemark: '',
    hasBrokenParts: false,
    brokenPartsRemark: '',
    hasPaintDamage: false,
    paintDamageRemark: '',
    hasSeatIssues: false,
    seatIssuesRemark: '',
    hasRust: false,
    rustRemark: '',
    hasOilLeakage: false,
    oilLeakageRemark: '',
    conditionRemarks: '',
    hasHorn: false,
    hornRemark: '',
    hasLights: false,
    lightsRemark: '',
    hasProtectiveCovers: false,
    protectiveCoversRemark: '',
    hasMissingPackaging: false,
    missingPackagingRemark: '',
    hasTyrePressure: false,
    tyrePressureRemark: '',
    hasTyreConditionCuts: false,
    tyreConditionCutsRemark: '',
    hasSareeGuardLegGuard: false,
    sareeGuardLegGuardRemark: '',
    hasMirrors: false,
    mirrorsRemark: '',
    hasToolKit: false,
    toolKitRemark: '',
    hasOwnerManual: false,
    ownerManualRemark: '',
    hasSpareKey: false,
    spareKeyRemark: '',
    hasPlateBracket: false,
    plateBracketRemark: '',
    hasIndicators: false,
    indicatorsRemark: '',
    hasInvoice: false,
    invoiceRemark: '',
    hasEwayBill: false,
    ewayBillRemark: '',
    hasDespatchList: false,
    despatchListRemark: '',
    hasPdiClearance: false,
    pdiClearanceRemark: '',
    damageRecorded: false,
    damageDetails: '',
    photoBase64: '',
    existingPhotoUrl: null,
  });

  // Fetch data only once on mount
  useEffect(() => {
    fetchExistingData();
  }, [documentId, barcodeNo]);

  // Handle back navigation protection separately
  useEffect(() => {
    const unsubscribe = navigation.addListener('beforeRemove', (e: any) => {
      if (readOnly || !hasChanges || saving) return;
      e.preventDefault();
      Alert.alert('Discard changes?', 'You have unsaved changes.', [
        { text: "Stay", style: 'cancel' },
        { text: 'Discard', style: 'destructive', onPress: () => navigation.dispatch(e.data.action) },
      ]);
    });
    return unsubscribe;
  }, [navigation, hasChanges, saving]);

  const fetchExistingData = async () => {
    setLoading(true);
    try {
      const resp = await fetch(`${API_BASE}/cbu/checksheet/${documentId}/${barcodeNo}?t=${Date.now()}`, {
        headers: {
          'Cache-Control': 'no-cache, no-store, must-revalidate',
          'Pragma': 'no-cache',
          'Expires': '0'
        }
      });
      const result = await resp.json();
      if (result.isSuccess && result.data) {
        const d = result.data;
        setFormData({
          ...formData,
          modelVariant: d.ModelVariant || '',
          modelColor: d.ModelColor || '',
          chassisNoMatch: !!d.ChassisNoMatch,
          chassisNoRemark: d.ChassisNoRemark || '',
          engineNoMatch: !!d.EngineNoMatch,
          engineNoRemark: d.EngineNoRemark || '',
          mfgDate: d.MfgDate ? d.MfgDate.split('T')[0] : '',
          odometerReading: d.OdometerReading || '',
          hasScratches: !!d.HasScratches,
          scratchesRemark: d.ScratchesRemark || '',
          hasDents: !!d.HasDents,
          dentsRemark: d.DentsRemark || '',
          hasBrokenParts: !!d.HasBrokenParts,
          brokenPartsRemark: d.BrokenPartsRemark || '',
          hasPaintDamage: !!d.HasPaintDamage,
          paintDamageRemark: d.PaintDamageRemark || '',
          hasSeatIssues: !!d.HasSeatIssues,
          seatIssuesRemark: d.SeatIssuesRemark || '',
          hasRust: !!d.HasRust,
          rustRemark: d.RustRemark || '',
          hasOilLeakage: !!d.HasOilLeakage,
          oilLeakageRemark: d.OilLeakageRemark || '',
          conditionRemarks: d.ConditionRemarks || '',
          hasHorn: !!d.HasHorn,
          hornRemark: d.HornRemark || '',
          hasLights: !!d.HasLights,
          lightsRemark: d.LightsRemark || '',
          hasProtectiveCovers: !!d.HasProtectiveCovers,
          protectiveCoversRemark: d.ProtectiveCoversRemark || '',
          hasMissingPackaging: !!d.HasMissingPackaging,
          missingPackagingRemark: d.MissingPackagingRemark || '',
          hasTyrePressure: !!d.HasTyrePressure,
          tyrePressureRemark: d.TyrePressureRemark || '',
          hasTyreConditionCuts: !!d.HasTyreConditionCuts,
          tyreConditionCutsRemark: d.TyreConditionCutsRemark || '',
          hasSareeGuardLegGuard: !!d.HasSareeGuardLegGuard,
          sareeGuardLegGuardRemark: d.SareeGuardLegGuardRemark || '',
          hasMirrors: !!d.HasMirrors,
          mirrorsRemark: d.MirrorsRemark || '',
          hasToolKit: !!d.HasToolKit,
          toolKitRemark: d.ToolKitRemark || '',
          hasOwnerManual: !!d.HasOwnerManual,
          ownerManualRemark: d.OwnerManualRemark || '',
          hasSpareKey: !!d.HasSpareKey,
          spareKeyRemark: d.SpareKeyRemark || '',
          hasPlateBracket: !!d.HasPlateBracket,
          plateBracketRemark: d.PlateBracketRemark || '',
          hasIndicators: !!d.HasIndicators,
          indicatorsRemark: d.IndicatorsRemark || '',
          hasInvoice: !!d.HasInvoice,
          invoiceRemark: d.InvoiceRemark || '',
          hasEwayBill: !!d.HasEwayBill,
          ewayBillRemark: d.EwayBillRemark || '',
          hasDespatchList: !!d.HasDespatchList,
          despatchListRemark: d.DespatchListRemark || '',
          hasPdiClearance: !!d.HasPdiClearance,
          pdiClearanceRemark: d.PdiClearanceRemark || '',
          damageRecorded: !!d.DamageRecorded,
          damageDetails: d.DamageDetails || '',
          existingPhotoUrl: d.PhotoUrl ? `${d.PhotoUrl}?t=${Date.now()}` : null,
        });
        setHasChanges(false);
      }
    } catch (error) {
      console.log('Error fetching CBU data:', error);
    } finally {
      setLoading(false);
    }
  };

  const updateField = (field: string, value: any) => {
    setFormData((prev: any) => ({ ...prev, [field]: value }));
    setHasChanges(true);
  };

  const toggleSection = (section: keyof typeof expandedSections) => {
    LayoutAnimation.configureNext(LayoutAnimation.Presets.easeInEaseOut);
    setExpandedSections(prev => ({ ...prev, [section]: !prev[section] }));
  };

  const takePhoto = () => {
    ImagePicker.launchCamera({ mediaType: 'photo', quality: 0.5, includeBase64: true }, (res) => {
      if (res.didCancel || res.errorCode) return;
      if (res.assets && res.assets[0].base64) {
        updateField('photoBase64', res.assets[0].base64);
      }
    });
  };

  const handleSave = async () => {
    setSaving(true);
    try {
      // Create request object
      const requestData = {
        ...formData,
        documentId: Number(documentId),
        barcodeNo: barcodeNo?.toString(),
        mfgDate: formData.mfgDate || null, 
      };

      const response = await fetch(`${API_BASE}/cbu/checksheet`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(requestData),
      });
      const result = await response.json();
      if (result.isSuccess) {
        // Local Cache: Mark as done
        try {
          const key = `CHECKLIST_DONE_${documentId}_${barcodeNo}`;
          await AsyncStorage.setItem(key, 'true');
        } catch (e) {
          console.log('Failed to save checklist status locally', e);
        }
        
        setHasChanges(false);
        Alert.alert('Success', 'Check sheet saved successfully.', [
          { text: 'OK', onPress: () => navigation.goBack() }
        ]);
      } else {
        Alert.alert('Error', result.message || 'Failed to save.');
      }
    } catch (error) {
      Alert.alert('Error', 'Connection failed.');
    } finally {
      setSaving(false);
    }
  };


  if (loading) return (
    <View className="flex-1 justify-center items-center bg-white"><ActivityIndicator size="large" color="#3b82f6" /><Text className="mt-2 text-gray-500">Loading form...</Text></View>
  );

  return (
    <KeyboardAvoidingView behavior={Platform.OS === 'ios' ? 'padding' : undefined} className="flex-1 bg-gray-50 rounded-t-3xl">
      <View className="w-full items-center pt-2"><View className="w-10 h-1.5 bg-gray-300 rounded-full" /></View>

      <View className="bg-white px-4 py-3 border-b border-gray-100 flex-row items-center justify-between">
        <View>
          <View className="flex-row items-center">
            <Text className="text-lg font-bold text-gray-800">CBU Check Sheet</Text>
            {readOnly && <View className="ml-2 bg-gray-100 px-2 py-0.5 rounded"><Text className="text-[10px] font-bold text-gray-400 uppercase">View Only</Text></View>}
          </View>
          <Text className="text-gray-500 text-sm">{barcodeNo}</Text>
        </View>
        <TouchableOpacity onPress={() => navigation.goBack()} className="bg-gray-100 p-2 rounded-full"><Icon name="close" size={20} color="#374151" /></TouchableOpacity>
      </View>

      <ScrollView className="flex-1 px-4 py-2" keyboardShouldPersistTaps="handled">
        <SectionHeader title="VEHICLE IDENTIFICATION" icon="card-account-details" color="bg-blue-600" expanded={expandedSections.ident} onToggle={() => toggleSection('ident')} />
        {expandedSections.ident && (
          <View className="bg-white p-3 rounded-b-xl mb-4 border-l border-r border-b border-blue-50">
            <View className="mb-3"><Text className="text-[10px] text-gray-500 font-bold uppercase">Model / Variant</Text><TextInput value={formData.modelVariant} editable={!readOnly} onChangeText={t => updateField('modelVariant', t)} className="border-b border-gray-100 py-1 text-gray-800" placeholder="Model name" /></View>
            <View className="mb-3"><Text className="text-[10px] text-gray-500 font-bold uppercase">Color</Text><TextInput value={formData.modelColor} editable={!readOnly} onChangeText={t => updateField('modelColor', t)} className="border-b border-gray-100 py-1 text-gray-800" placeholder="Color" /></View>
            <CheckpointRow label="Chassis No Match?" statusField="chassisNoMatch" remarkField="chassisNoRemark" value={formData.chassisNoMatch} remark={formData.chassisNoRemark} onUpdate={updateField} disabled={readOnly} />
            <CheckpointRow label="Engine No Match?" statusField="engineNoMatch" remarkField="engineNoRemark" value={formData.engineNoMatch} remark={formData.engineNoRemark} onUpdate={updateField} disabled={readOnly} />
            <View className="mt-2">
              <Text className="text-[10px] text-gray-500 font-bold uppercase">Mfg Date</Text>
              <View className="flex-row items-center border-b border-gray-100">
                <TextInput
                  value={formData.mfgDate}
                  editable={!readOnly}
                  onChangeText={t => updateField('mfgDate', t)}
                  className="flex-1 py-1 text-gray-800"
                  placeholder="YYYY-MM-DD"
                />
                {!readOnly && (
                  <TouchableOpacity
                    onPress={() => {
                      setDpStep('year');
                      setShowDatePicker(prev => !prev);
                    }}
                    className="p-1"
                  >
                    <Icon name="calendar-month" size={22} color={showDatePicker ? '#1d4ed8' : '#2563eb'} />
                  </TouchableOpacity>
                )}
              </View>

              {showDatePicker && (() => {
                const currentYear = new Date().getFullYear();
                const years = Array.from({ length: 100 }, (_, i) => currentYear - i);
                const months = [
                  { id: '01', label: 'Jan' }, { id: '02', label: 'Feb' }, { id: '03', label: 'Mar' },
                  { id: '04', label: 'Apr' }, { id: '05', label: 'May' }, { id: '06', label: 'Jun' },
                  { id: '07', label: 'Jul' }, { id: '08', label: 'Aug' }, { id: '09', label: 'Sep' },
                  { id: '10', label: 'Oct' }, { id: '11', label: 'Nov' }, { id: '12', label: 'Dec' },
                ];
                const daysInMonth = new Date(parseInt(dpYear), parseInt(dpMonth), 0).getDate();
                const days = Array.from({ length: daysInMonth }, (_, i) => (i + 1).toString().padStart(2, '0'));

                return (
                  <View className="mt-2 bg-blue-50 rounded-xl p-3 border border-blue-100">
                    {/* Step tabs */}
                    <View className="flex-row mb-3 bg-white rounded-lg overflow-hidden border border-blue-100">
                      {(['year', 'month', 'day'] as const).map(step => (
                        <TouchableOpacity
                          key={step}
                          onPress={() => setDpStep(step)}
                          style={{ flex: 1, paddingVertical: 7, backgroundColor: dpStep === step ? '#2563eb' : '#fff', alignItems: 'center' }}
                        >
                          <Text style={{ fontWeight: '700', fontSize: 12, color: dpStep === step ? '#fff' : '#64748b' }}>
                            {step === 'year' ? dpYear : step === 'month' ? (months.find(m => m.id === dpMonth)?.label ?? 'Month') : 'Day'}
                          </Text>
                        </TouchableOpacity>
                      ))}
                    </View>

                    {/* Year grid */}
                    {dpStep === 'year' && (
                      <View style={{ height: 200 }}>
                        <ScrollView nestedScrollEnabled={true}>
                          <View style={{ flexDirection: 'row', flexWrap: 'wrap' }}>
                            {years.map(y => (
                              <TouchableOpacity
                                key={y}
                                onPress={() => { setDpYear(y.toString()); setDpStep('month'); }}
                                style={{
                                  width: '30%', margin: '1.5%', paddingVertical: 8, borderRadius: 8,
                                  backgroundColor: dpYear === y.toString() ? '#2563eb' : '#fff',
                                  alignItems: 'center', borderWidth: 1,
                                  borderColor: dpYear === y.toString() ? '#2563eb' : '#e2e8f0',
                                }}
                              >
                                <Text style={{ fontWeight: '700', fontSize: 13, color: dpYear === y.toString() ? '#fff' : '#374151' }}>{y}</Text>
                              </TouchableOpacity>
                            ))}
                          </View>
                        </ScrollView>
                      </View>
                    )}

                    {/* Month grid */}
                    {dpStep === 'month' && (
                      <View style={{ flexDirection: 'row', flexWrap: 'wrap' }}>
                        {months.map(m => (
                          <TouchableOpacity
                            key={m.id}
                            onPress={() => { setDpMonth(m.id); setDpStep('day'); }}
                            style={{
                              width: '30%', margin: '1.5%', paddingVertical: 8, borderRadius: 8,
                              backgroundColor: dpMonth === m.id ? '#2563eb' : '#fff',
                              alignItems: 'center', borderWidth: 1,
                              borderColor: dpMonth === m.id ? '#2563eb' : '#e2e8f0',
                            }}
                          >
                            <Text style={{ fontWeight: '700', fontSize: 13, color: dpMonth === m.id ? '#fff' : '#374151' }}>{m.label}</Text>
                          </TouchableOpacity>
                        ))}
                      </View>
                    )}

                    {/* Day grid */}
                    {dpStep === 'day' && (
                      <View style={{ flexDirection: 'row', flexWrap: 'wrap' }}>
                        {days.map(d => (
                          <TouchableOpacity
                            key={d}
                            onPress={() => {
                              updateField('mfgDate', `${dpYear}-${dpMonth}-${d}`);
                              setShowDatePicker(false);
                            }}
                            style={{
                              width: '13%', margin: '0.5%', paddingVertical: 7, borderRadius: 6,
                              backgroundColor: formData.mfgDate === `${dpYear}-${dpMonth}-${d}` ? '#2563eb' : '#fff',
                              alignItems: 'center', borderWidth: 1,
                              borderColor: formData.mfgDate === `${dpYear}-${dpMonth}-${d}` ? '#2563eb' : '#e2e8f0',
                            }}
                          >
                            <Text style={{ fontWeight: '600', fontSize: 12, color: formData.mfgDate === `${dpYear}-${dpMonth}-${d}` ? '#fff' : '#374151' }}>{parseInt(d)}</Text>
                          </TouchableOpacity>
                        ))}
                      </View>
                    )}
                  </View>
                );
              })()}
            </View>
          </View>
        )}

        <SectionHeader title="PHYSICAL CONDITION" icon="car-wrench" color="bg-orange-600" expanded={expandedSections.cond} onToggle={() => toggleSection('cond')} />
        {expandedSections.cond && (
          <View className="bg-white p-3 rounded-b-xl mb-4 border-l border-r border-b border-orange-50">
            <CheckpointRow label="Scratches on body?" statusField="hasScratches" remarkField="scratchesRemark" value={formData.hasScratches} remark={formData.scratchesRemark} onUpdate={updateField} disabled={readOnly} />
            <CheckpointRow label="Dents on panels?" statusField="hasDents" remarkField="dentsRemark" value={formData.hasDents} remark={formData.dentsRemark} onUpdate={updateField} disabled={readOnly} />
            <CheckpointRow label="Broken plastic parts?" statusField="hasBrokenParts" remarkField="brokenPartsRemark" value={formData.hasBrokenParts} remark={formData.brokenPartsRemark} onUpdate={updateField} disabled={readOnly} />
            <CheckpointRow label="Paint damage?" statusField="hasPaintDamage" remarkField="paintDamageRemark" value={formData.hasPaintDamage} remark={formData.paintDamageRemark} onUpdate={updateField} disabled={readOnly} />
            <CheckpointRow label="Seat condition issues?" statusField="hasSeatIssues" remarkField="seatIssuesRemark" value={formData.hasSeatIssues} remark={formData.seatIssuesRemark} onUpdate={updateField} disabled={readOnly} />
            <CheckpointRow label="Rust marks?" statusField="hasRust" remarkField="rustRemark" value={formData.hasRust} remark={formData.rustRemark} onUpdate={updateField} disabled={readOnly} />
            <CheckpointRow label="Oil leakage?" statusField="hasOilLeakage" remarkField="oilLeakageRemark" value={formData.hasOilLeakage} remark={formData.oilLeakageRemark} onUpdate={updateField} disabled={readOnly} />
            <View className="mt-2"><Text className="text-[10px] text-gray-500 font-bold uppercase">Condition Remarks (General)</Text><TextInput value={formData.conditionRemarks} editable={!readOnly} onChangeText={t => updateField('conditionRemarks', t)} className="border-b border-gray-100 py-1 text-gray-800" placeholder="Any general condition notes" /></View>
            <View className="mt-3"><Text className="text-[10px] text-gray-500 font-bold uppercase">Odometer Reading</Text><TextInput value={formData.odometerReading} editable={!readOnly} onChangeText={t => updateField('odometerReading', t)} className="border-b border-gray-100 py-1 text-gray-800" placeholder="e.g. 5 km" /></View>
          </View>
        )}

        <SectionHeader title="ADDITIONAL CHECKS" icon="clipboard-plus" color="bg-teal-600" expanded={expandedSections.extra} onToggle={() => toggleSection('extra')} />
        {expandedSections.extra && (
          <View className="bg-white p-3 rounded-b-xl mb-4 border-l border-r border-b border-teal-50">
            <CheckpointRow label="Horn Working?" statusField="hasHorn" remarkField="hornRemark" value={formData.hasHorn} remark={formData.hornRemark} onUpdate={updateField} disabled={readOnly} />
            <CheckpointRow label="All Lights Functional?" statusField="hasLights" remarkField="lightsRemark" value={formData.hasLights} remark={formData.lightsRemark} onUpdate={updateField} disabled={readOnly} />
            <CheckpointRow label="Protective Covers Intact?" statusField="hasProtectiveCovers" remarkField="protectiveCoversRemark" value={formData.hasProtectiveCovers} remark={formData.protectiveCoversRemark} onUpdate={updateField} disabled={readOnly} />
            <CheckpointRow label="Any Missing Packaging?" statusField="hasMissingPackaging" remarkField="missingPackagingRemark" value={formData.hasMissingPackaging} remark={formData.missingPackagingRemark} onUpdate={updateField} disabled={readOnly} />
            <CheckpointRow label="Tyre pressure OK?" statusField="hasTyrePressure" remarkField="tyrePressureRemark" value={formData.hasTyrePressure} remark={formData.tyrePressureRemark} onUpdate={updateField} disabled={readOnly} />
            <CheckpointRow label="Tyre Condition / Cuts?" statusField="hasTyreConditionCuts" remarkField="tyreConditionCutsRemark" value={formData.hasTyreConditionCuts} remark={formData.tyreConditionCutsRemark} onUpdate={updateField} disabled={readOnly} />
            <CheckpointRow label="Saree/Leg Guard Intact?" statusField="hasSareeGuardLegGuard" remarkField="sareeGuardLegGuardRemark" value={formData.hasSareeGuardLegGuard} remark={formData.sareeGuardLegGuardRemark} onUpdate={updateField} disabled={readOnly} />
          </View>
        )}

        <SectionHeader title="ACCESSORIES CHECK" icon="toolbox" color="bg-green-600" expanded={expandedSections.acc} onToggle={() => toggleSection('acc')} />
        {expandedSections.acc && (
          <View className="bg-white p-3 rounded-b-xl mb-4 border-l border-r border-b border-green-50">
            <CheckpointRow label="Side Mirrors" statusField="hasMirrors" remarkField="mirrorsRemark" value={formData.hasMirrors} remark={formData.mirrorsRemark} onUpdate={updateField} disabled={readOnly} />
            <CheckpointRow label="Tool Kit" statusField="hasToolKit" remarkField="toolKitRemark" value={formData.hasToolKit} remark={formData.toolKitRemark} onUpdate={updateField} disabled={readOnly} />
            <CheckpointRow label="Owner Manual" statusField="hasOwnerManual" remarkField="ownerManualRemark" value={formData.hasOwnerManual} remark={formData.ownerManualRemark} onUpdate={updateField} disabled={readOnly} />
            <CheckpointRow label="Spare Key" statusField="hasSpareKey" remarkField="spareKeyRemark" value={formData.hasSpareKey} remark={formData.spareKeyRemark} onUpdate={updateField} disabled={readOnly} />
            <CheckpointRow label="Plate Bracket" statusField="hasPlateBracket" remarkField="plateBracketRemark" value={formData.hasPlateBracket} remark={formData.plateBracketRemark} onUpdate={updateField} disabled={readOnly} />
            <CheckpointRow label="Indicators Working" statusField="hasIndicators" remarkField="indicatorsRemark" value={formData.hasIndicators} remark={formData.indicatorsRemark} onUpdate={updateField} disabled={readOnly} />
          </View>
        )}

        <SectionHeader title="DOCUMENTATION" icon="file-document-check" color="bg-indigo-600" expanded={expandedSections.doc} onToggle={() => toggleSection('doc')} />
        {expandedSections.doc && (
          <View className="bg-white p-3 rounded-b-xl mb-4 border-l border-r border-b border-indigo-50">
            <CheckpointRow label="Invoice Copy" statusField="hasInvoice" remarkField="invoiceRemark" value={formData.hasInvoice} remark={formData.invoiceRemark} onUpdate={updateField} disabled={readOnly} />
            <CheckpointRow label="E-Way Bill" statusField="hasEwayBill" remarkField="ewayBillRemark" value={formData.hasEwayBill} remark={formData.ewayBillRemark} onUpdate={updateField} disabled={readOnly} />
            <CheckpointRow label="Despatch List" statusField="hasDespatchList" remarkField="despatchListRemark" value={formData.hasDespatchList} remark={formData.despatchListRemark} onUpdate={updateField} disabled={readOnly} />
            <CheckpointRow label="PDI Clearance" statusField="hasPdiClearance" remarkField="pdiClearanceRemark" value={formData.hasPdiClearance} remark={formData.pdiClearanceRemark} onUpdate={updateField} disabled={readOnly} />
          </View>
        )}

        <SectionHeader title="VEHICLE PHOTO" icon="camera" color="bg-purple-600" expanded={expandedSections.photo} onToggle={() => toggleSection('photo')} />
        {expandedSections.photo && (
          <View className="bg-white p-3 rounded-b-xl mb-10 border-l border-r border-b border-purple-50">
            <View className="mb-4">
              <Text className="text-gray-500 text-xs mb-2">Capture a clear photo of the vehicle condition.</Text>
              {formData.photoBase64 || formData.existingPhotoUrl ? (
                <View className="relative">
                  <Image 
                    source={{ uri: formData.photoBase64 ? `data:image/jpeg;base64,${formData.photoBase64}` : formData.existingPhotoUrl }} 
                    className="w-full h-48 rounded-xl bg-gray-100" 
                    resizeMode="cover"
                  />
                  {!readOnly && (
                    <TouchableOpacity 
                      onPress={takePhoto}
                      className="absolute bottom-2 right-2 bg-blue-600 p-2 rounded-full shadow"
                    >
                      <Icon name="camera-retake" size={20} color="#fff" />
                    </TouchableOpacity>
                  )}
                </View>
              ) : (
                <TouchableOpacity 
                  onPress={takePhoto}
                  disabled={readOnly}
                  className="w-full h-40 border-2 border-dashed border-gray-200 rounded-xl flex-row justify-center items-center bg-gray-50"
                >
                  <Icon name="camera-plus" size={32} color="#94a3b8" />
                  <Text className="ml-2 text-gray-400 font-bold">{readOnly ? 'No Photo Available' : 'Capture Photo'}</Text>
                </TouchableOpacity>
              )}
            </View>
            <CheckpointRow label="Final Damage Recorded?" statusField="damageRecorded" remarkField="damageDetails" value={formData.damageRecorded} remark={formData.damageDetails} onUpdate={updateField} disabled={readOnly} />
          </View>
        )}
      </ScrollView>

      {!readOnly && (
        <View className="bg-white border-t border-gray-200" style={{ padding: 16, paddingBottom: Math.max(insets.bottom, 16) }}>
          <TouchableOpacity onPress={handleSave} disabled={saving} className={`h-12 rounded-xl flex-row justify-center items-center ${saving ? 'bg-blue-300' : 'bg-blue-600'}`}>
            {saving ? <ActivityIndicator color="#fff" /> : <><Icon name="content-save-check" size={20} color="#fff" /><Text className="text-white font-bold ml-2">Submit Check Sheet</Text></>}
          </TouchableOpacity>
        </View>
      )}
    </KeyboardAvoidingView>
  );
};

export default CbuCheckSheetScreen;
