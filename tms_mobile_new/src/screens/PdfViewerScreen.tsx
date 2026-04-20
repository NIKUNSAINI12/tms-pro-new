import React, { useLayoutEffect, useState, useEffect } from 'react';
import { View, StyleSheet, TouchableOpacity, Share, Alert, Platform, Text, Linking, ActivityIndicator, Dimensions } from 'react-native';
import Pdf from 'react-native-pdf';
import Icon from 'react-native-vector-icons/MaterialCommunityIcons';
import ReactNativeBlobUtil from 'react-native-blob-util';

const PdfViewerScreen = ({ navigation, route }: any) => {
  const { pdfUrl, docketNo } = route.params;
  const [loading, setLoading] = useState(true);
  const [localPath, setLocalPath] = useState<string | null>(null);
  const [errorDetails, setErrorDetails] = useState<string | null>(null);

  console.log("[PdfViewer] URL:", pdfUrl);

  const safeOpenURL = async (url: string) => {
    try {
      const supported = await Linking.canOpenURL(url);
      if (supported) {
        await Linking.openURL(url);
      } else {
        Alert.alert('Error', 'Cannot open this URL: ' + url);
      }
    } catch (err: any) {
      console.error("[PdfViewer] Linking Error:", err);
      Alert.alert('Error', 'Failed to open URL: ' + err.message);
    }
  };

  useEffect(() => {
    const downloadPdf = async () => {
      try {
        setLoading(true);
        setErrorDetails(null);
        
        const { config, fs } = ReactNativeBlobUtil;
        const dir = fs.dirs.CacheDir;
        const path = `${dir}/${docketNo}.pdf`;

        console.log("[PdfViewer] Downloading to:", path);

        const res = await ReactNativeBlobUtil.config({
          path: path,
          fileCache: true,
        }).fetch('GET', pdfUrl);

        const status = res.info().status;
        console.log("[PdfViewer] Download Status:", status);

        if (status === 200) {
          const exists = await fs.exists(path);
          if (exists) {
            setLocalPath(path);
            setLoading(false);
            console.log("[PdfViewer] Local Path set and verified:", path);
          } else {
            throw new Error("File saved but could not be found immediately after.");
          }
        } else {
          throw new Error(`Server returned status ${status}`);
        }
      } catch (err: any) {
        console.error("[PdfViewer] Download Failed:", err);
        setErrorDetails(err.message);
        setLoading(false);
      }
    };

    downloadPdf();
    
    // Cleanup: try to remove the file when unmounting (optional but good practice)
    return () => {
      if (localPath) {
        ReactNativeBlobUtil.fs.unlink(localPath).catch(() => {});
      }
    };
  }, [pdfUrl, docketNo]);

  const handleDownload = async () => {
    try {
      setLoading(true);
      const { fs } = ReactNativeBlobUtil;
      const downloads = fs.dirs.DownloadDir;
      const destPath = `${downloads}/${docketNo}_${Date.now()}.pdf`;

      console.log("[PdfViewer] Downloading to system gallery/downloads:", destPath);

      await ReactNativeBlobUtil.config({
        path: destPath,
        addAndroidDownloads: {
          useDownloadManager: true,
          notification: true,
          path: destPath,
          description: 'Downloading Docket PDF',
          mime: 'application/pdf',
        }
      }).fetch('GET', pdfUrl);

      Alert.alert('Success', 'PDF saved to Downloads folder');
      setLoading(false);
    } catch (err: any) {
      console.error("[PdfViewer] Download to system failed:", err);
      Alert.alert('Download Error', err.message);
      setLoading(false);
    }
  };

  const handleShare = async () => {
    try {
      // For WhatsApp to make it clickable, the URL should be on its own line or isolated
      const message = `Check out this Docket PDF (${docketNo}):\n\n${pdfUrl}`;
      
      console.log("[PdfViewer] Sharing Message:", message);
      
      await Share.share({
        message: message,
        url: pdfUrl,
        title: `Docket ${docketNo}`,
      });
    } catch (error: any) {
      console.error("[PdfViewer] Share Error:", error);
      Alert.alert('Share Error', error.message);
    }
  };

  useLayoutEffect(() => {
    navigation.setOptions({
       headerShown: true,
      title: `Docket ${docketNo}`,
    });
  }, [navigation, docketNo]);

  return (
    <View style={styles.container}>
      {localPath ? (
        <View style={{ flex: 1 }}>
          <Pdf
            source={{ uri: (Platform.OS === 'android' ? 'file://' : '') + localPath, cache: false }}
            onPageChanged={(page, numberOfPages) => {
              console.log(`[PdfViewer] Page: ${page}/${numberOfPages}`);
            }}
            onError={(error) => {
              console.error("[PdfViewer] Component Error:", error);
              Alert.alert('View Error', 'Render failed. Try opening externally.', [
                { text: 'Open Externally', onPress: () => safeOpenURL(pdfUrl) },
                { text: 'Cancel', style: 'cancel' }
              ]);
            }}
            style={styles.pdf}
          />
          
          {/* Modern Glassmorphic Action Bar */}
          <View style={styles.glassBar}>
            <TouchableOpacity 
              onPress={handleShare} 
              style={[styles.glassBtn, { backgroundColor: '#6200EE15' }]}
              activeOpacity={0.7}
            >
              <Icon name="share-variant-outline" size={24} color="#6200EE" />
              <Text style={[styles.glassBtnText, { color: '#6200EE' }]}>Share</Text>
            </TouchableOpacity>
            
            <TouchableOpacity 
              onPress={handleDownload} 
              style={[styles.glassBtn, { backgroundColor: '#2196F320' }]}
              activeOpacity={0.7}
            >
              <Icon name="content-save-outline" size={24} color="#1976D2" />
              <Text style={[styles.glassBtnText, { color: '#1976D2' }]}>Save</Text>
            </TouchableOpacity>

            <TouchableOpacity 
              onPress={() => safeOpenURL(pdfUrl)} 
              style={[styles.glassBtn, { backgroundColor: '#607D8B20' }]}
              activeOpacity={0.7}
            >
              <Icon name="open-in-new" size={24} color="#455A64" />
              <Text style={[styles.glassBtnText, { color: '#455A64' }]}>Browser</Text>
            </TouchableOpacity>
          </View>
        </View>
      ) : !loading && errorDetails && (
        <View style={styles.errorContainer}>
          <Icon name="alert-circle-outline" size={64} color="#FF5252" />
          <Text style={styles.errorTitle}>Oops! Something went wrong</Text>
          <Text style={styles.errorText}>We couldn't load the PDF. It might be missing on the server or your connection is unstable.</Text>
          <TouchableOpacity onPress={() => safeOpenURL(pdfUrl)} style={styles.retryBtn}>
            <Text style={styles.retryBtnText}>Open in System Viewer</Text>
          </TouchableOpacity>
        </View>
      )}
      
      {loading && (
        <View style={styles.loadingOverlay}>
          <ActivityIndicator size="large" color="#1E88E5" />
          <Text style={styles.loadingText}>Fetching Document...</Text>
        </View>
      )}
    </View>
  );
};

const styles = StyleSheet.create({
  container: {
    flex: 1,
    backgroundColor: '#F8F9FA',
  },
  pdf: {
    flex: 1,
    width: Dimensions.get('window').width,
    height: Dimensions.get('window').height,
    backgroundColor: '#F8F9FA',
  },
  loadingOverlay: {
    ...StyleSheet.absoluteFillObject,
    backgroundColor: 'rgba(255,255,255,0.95)',
    justifyContent: 'center',
    alignItems: 'center',
    zIndex: 1000,
  },
  loadingText: {
    marginTop: 15,
    color: '#1E88E5',
    fontWeight: '700',
    fontSize: 16,
    letterSpacing: 0.5,
  },
  errorContainer: {
    flex: 1,
    justifyContent: 'center',
    alignItems: 'center',
    padding: 40,
    backgroundColor: '#fff',
  },
  errorTitle: {
    fontSize: 20,
    fontWeight: '800',
    color: '#212121',
    marginTop: 20,
    textAlign: 'center',
  },
  errorText: {
    fontSize: 14,
    color: '#757575',
    textAlign: 'center',
    marginTop: 12,
    marginBottom: 30,
    lineHeight: 20,
  },
  retryBtn: {
    backgroundColor: '#1E88E5',
    paddingHorizontal: 24,
    paddingVertical: 14,
    borderRadius: 16,
    elevation: 4,
    shadowColor: '#1E88E5',
    shadowOffset: { width: 0, height: 4 },
    shadowOpacity: 0.3,
    shadowRadius: 8,
  },
  retryBtnText: {
    color: '#fff',
    fontWeight: 'bold',
    fontSize: 15,
  },
  glassBar: {
    position: 'absolute',
    bottom: 40,
    left: 20,
    right: 20,
    height: 70,
    backgroundColor: 'rgba(255, 255, 255, 0.85)',
    borderRadius: 35,
    flexDirection: 'row',
    justifyContent: 'space-around',
    alignItems: 'center',
    paddingHorizontal: 10,
    borderWidth: 1,
    borderColor: 'rgba(255, 255, 255, 0.5)',
    elevation: 20,
    shadowColor: '#000',
    shadowOffset: { width: 0, height: 10 },
    shadowOpacity: 0.15,
    shadowRadius: 20,
  },
  glassBtn: {
    flexDirection: 'row',
    alignItems: 'center',
    paddingHorizontal: 16,
    paddingVertical: 10,
    borderRadius: 25,
  },
  glassBtnText: {
    fontWeight: 'bold',
    fontSize: 13,
    marginLeft: 8,
  },
});

export default PdfViewerScreen;
