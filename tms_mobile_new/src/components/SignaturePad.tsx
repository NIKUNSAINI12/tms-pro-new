import React, { useRef, useState } from 'react';
import { View, Text, StyleSheet, TouchableOpacity, Modal, ActivityIndicator, Vibration } from 'react-native';
import { WebView } from 'react-native-webview';

interface SignaturePadProps {
  visible: boolean;
  onSave: (base64: string) => void;
  onClose: () => void;
}

const SignaturePad: React.FC<SignaturePadProps> = ({ visible, onSave, onClose }) => {
  const webViewRef = useRef<WebView>(null);
  const [loading, setLoading] = useState(true);

  const htmlContent = `
    <!DOCTYPE html>
    <html>
      <head>
        <meta name="viewport" content="width=device-width, initial-scale=1.0, maximum-scale=1.0, user-scalable=no" />
        <style>
          body, html { margin: 0; padding: 0; width: 100%; height: 100%; overflow: hidden; background-color: #f8fafc; }
          canvas { width: 100%; height: 100%; cursor: crosshair; touch-action: none; }
          .hint { position: absolute; top: 10px; left: 10px; color: #94a3b8; font-family: sans-serif; pointer-events: none; font-size: 14px; }
        </style>
      </head>
      <body>
        <div class="hint">Sign here...</div>
        <canvas id="signature-pad"></canvas>
        <script>
          const canvas = document.getElementById('signature-pad');
          const ctx = canvas.getContext('2d');
          let drawing = false;

          function resizeCanvas() {
            const ratio = Math.max(window.devicePixelRatio || 1, 1);
            canvas.width = canvas.offsetWidth * ratio;
            canvas.height = canvas.offsetHeight * ratio;
            ctx.scale(ratio, ratio);
            
            // Fix: Fill with white background to avoid "black" transparency issues
            ctx.fillStyle = '#ffffff';
            ctx.fillRect(0, 0, canvas.width, canvas.height);
            
            ctx.lineWidth = 2;
            ctx.lineCap = 'round';
            ctx.strokeStyle = '#000';
          }

          window.addEventListener('resize', resizeCanvas);
          setTimeout(resizeCanvas, 100);

          function getPos(e) {
            const rect = canvas.getBoundingClientRect();
            const clientX = e.touches ? e.touches[0].clientX : e.clientX;
            const clientY = e.touches ? e.touches[0].clientY : e.clientY;
            return { x: clientX - rect.left, y: clientY - rect.top };
          }

          function startDrawing(e) {
            drawing = true;
            document.querySelector('.hint').style.display = 'none';
            const pos = getPos(e);
            ctx.beginPath();
            ctx.moveTo(pos.x, pos.y);
          }

          function draw(e) {
            if (!drawing) return;
            const pos = getPos(e);
            ctx.lineTo(pos.x, pos.y);
            ctx.stroke();
          }

          function stopDrawing() {
            drawing = false;
          }

          canvas.addEventListener('touchstart', startDrawing);
          canvas.addEventListener('touchmove', draw);
          canvas.addEventListener('touchend', stopDrawing);
          canvas.addEventListener('mousedown', startDrawing);
          canvas.addEventListener('mousemove', draw);
          canvas.addEventListener('mouseup', stopDrawing);

          // Define global functions for RN to call directly
          window.clearPad = function() {
            ctx.fillStyle = '#ffffff';
            ctx.fillRect(0, 0, canvas.width, canvas.height);
            document.querySelector('.hint').style.display = 'block';
          };

          window.savePad = function() {
            try {
              const dataUrl = canvas.toDataURL('image/png'); // PNG is more standard
              window.ReactNativeWebView.postMessage(dataUrl);
            } catch (err) {
              window.ReactNativeWebView.postMessage('ERROR:' + err.message);
            }
          };
        </script>
      </body>
    </html>
  `;

  const handleMessage = (event: any) => {
    const data = event.nativeEvent.data;
    if (data && data.startsWith('data:image')) {
      Vibration.vibrate(50);
      onSave(data);
    } else if (data && data.startsWith('ERROR:')) {
      console.warn('Signature Export Error:', data);
    }
  };

  const handleClear = () => {
    webViewRef.current?.injectJavaScript("window.clearPad(); true;");
    Vibration.vibrate(30);
  };

  const handleSave = () => {
    webViewRef.current?.injectJavaScript("window.savePad(); true;");
  };

  return (
    <Modal visible={visible} animationType="slide" transparent={true}>
      <View style={styles.modalOverlay}>
        <View style={styles.container}>
          <View style={styles.header}>
            <Text style={styles.title}>E-Signature</Text>
            <TouchableOpacity onPress={onClose} style={styles.closeBtn}>
              <Text style={styles.closeText}>✕</Text>
            </TouchableOpacity>
          </View>
          
          <View style={styles.padWrapper}>
            <WebView
              ref={webViewRef}
              source={{ html: htmlContent }}
              onLoadEnd={() => setLoading(false)}
              onMessage={handleMessage}
              scrollEnabled={false}
              overScrollMode="never"
              javaScriptEnabled={true}
              domStorageEnabled={true}
              androidLayerType="software"
              style={{ backgroundColor: 'transparent' }}
              originWhitelist={['*']}
            />
            {loading && (
              <View style={styles.loading}>
                <ActivityIndicator size="large" color="#10B981" />
              </View>
            )}
          </View>

          <View style={styles.footer}>
            <TouchableOpacity onPress={handleClear} style={styles.clearBtn}>
              <Text style={styles.clearBtnText}>Clear Pad</Text>
            </TouchableOpacity>
            <TouchableOpacity onPress={handleSave} style={styles.saveBtn}>
              <Text style={styles.saveBtnText}>Save Signature</Text>
            </TouchableOpacity>
          </View>
        </View>
      </View>
    </Modal>
  );
};

const styles = StyleSheet.create({
  modalOverlay: {
    flex: 1,
    backgroundColor: 'rgba(0,0,0,0.6)',
    justifyContent: 'center',
    padding: 20,
  },
  container: {
    backgroundColor: '#fff',
    borderRadius: 16,
    overflow: 'hidden',
    height: 450,
    elevation: 10,
  },
  header: {
    flexDirection: 'row',
    justifyContent: 'space-between',
    alignItems: 'center',
    padding: 16,
    borderBottomWidth: 1,
    borderBottomColor: '#f1f5f9',
  },
  title: {
    fontSize: 18,
    fontWeight: '700',
    color: '#1e293b',
  },
  closeBtn: {
    padding: 4,
  },
  closeText: {
    fontSize: 20,
    color: '#94a3b8',
    fontWeight: '600',
  },
  padWrapper: {
    flex: 1,
    backgroundColor: '#f8fafc',
    margin: 16,
    borderRadius: 8,
    borderWidth: 1,
    borderColor: '#e2e8f0',
    overflow: 'hidden',
  },
  loading: {
    ...StyleSheet.absoluteFillObject,
    backgroundColor: '#f8fafc',
    justifyContent: 'center',
    alignItems: 'center',
  },
  footer: {
    flexDirection: 'row',
    padding: 16,
    gap: 12,
  },
  clearBtn: {
    flex: 1,
    paddingVertical: 12,
    borderRadius: 8,
    borderWidth: 1,
    borderColor: '#e2e8f0',
    alignItems: 'center',
  },
  clearBtnText: {
    color: '#64748b',
    fontWeight: '600',
  },
  saveBtn: {
    flex: 2,
    backgroundColor: '#10B981',
    paddingVertical: 12,
    borderRadius: 8,
    alignItems: 'center',
  },
  saveBtnText: {
    color: '#fff',
    fontWeight: '700',
  },
});

export default SignaturePad;
