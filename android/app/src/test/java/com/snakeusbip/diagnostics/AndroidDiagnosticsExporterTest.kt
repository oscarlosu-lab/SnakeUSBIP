package com.snakeusbip.diagnostics

import org.junit.Assert.assertFalse
import org.junit.Assert.assertNotNull
import org.junit.Assert.assertTrue
import org.junit.Test
import java.io.File
import java.util.zip.ZipFile

class AndroidDiagnosticsExporterTest {

    @Test
    fun buildSummaryAndCreateZip_producesValidUtf8Archive() {
        val snapshot = DiagnosticSnapshot(
            appName = "SnakeUSBIP",
            appVersion = "1.4.9",
            versionCode = 14,
            deviceModel = "TestDevice",
            androidVersion = "14",
            sdkInt = 34,
            serverPort = 3240,
            sunshinePort = 47989,
            bindAddress = "",
            isRootAvailable = false,
            esports8000Hz = true,
            keepAwake = true,
            autostartOnBoot = false,
            autostartOnUsb = false,
            kioskMode = false,
            usbDevicesSummary = listOf("34A4:0001 | /dev/bus/usb/001/002 | Dream Air"),
            appLogs = listOf("[12:00:00.000] Server initialized"),
            logcatLines = listOf("I/UsbIp: ready")
        )

        val summary = AndroidDiagnosticsExporter.buildSummaryText(snapshot)
        assertTrue(summary.contains("SnakeUSBIP Android Diagnostic Report"))
        assertTrue(summary.contains("1.4.9"))
        assertTrue(summary.contains("34A4:0001"))

        val tempZip = File.createTempFile("snakeusbip_android_diag_", ".zip")
        try {
            val out = AndroidDiagnosticsExporter.createDiagnosticZip(tempZip, snapshot)
            assertTrue(out.exists())
            assertTrue(out.length() > 100L)

            ZipFile(out).use { zip ->
                val summaryEntry = zip.getEntry("summary.txt")
                val appLogsEntry = zip.getEntry("app_logs.txt")
                val logcatEntry = zip.getEntry("logcat.txt")
                val fingerprintEntry = zip.getEntry("hardware_fingerprint.json")
                assertNotNull(summaryEntry)
                assertNotNull(appLogsEntry)
                assertNotNull(logcatEntry)
                assertNotNull(fingerprintEntry)

                val zipSummary = zip.getInputStream(summaryEntry).bufferedReader(Charsets.UTF_8).readText()
                assertTrue(zipSummary.contains("Dream Air"))
                assertFalse(zipSummary.isBlank())

                val fingerprintJson = zip.getInputStream(fingerprintEntry).bufferedReader(Charsets.UTF_8).readText()
                assertTrue(fingerprintJson.contains("\"schema_version\": 1"))
                assertTrue(fingerprintJson.contains("\"os_platform\": \"android\""))
                assertTrue(fingerprintJson.contains("\"vid_pid\": \"34a4:0001\""))
                assertFalse(fingerprintJson.contains("/dev/bus/usb"))
                assertFalse(fingerprintJson.contains("TestDevice"))
                assertFalse(fingerprintJson.contains("Dream Air"))
            }
        } finally {
            tempZip.delete()
        }
    }

    @Test
    fun buildHardwareFingerprintJson_excludesPiiAndParsesClasses() {
        val snapshot = DiagnosticSnapshot(
            appName = "SnakeUSBIP",
            appVersion = "1.5.0",
            versionCode = 19,
            deviceModel = "Pixel 9",
            androidVersion = "15",
            sdkInt = 35,
            serverPort = 3240,
            sunshinePort = 47989,
            bindAddress = "192.168.1.50",
            isRootAvailable = true,
            esports8000Hz = false,
            keepAwake = true,
            autostartOnBoot = false,
            autostartOnUsb = false,
            kioskMode = false,
            usbDevicesSummary = listOf("28DE:1304 | /dev/bus/usb/001/003 | Steam Controller | class=3 | ifaces=2 | perm=true"),
            appLogs = emptyList()
        )
        val json = AndroidDiagnosticsExporter.buildHardwareFingerprintJson(snapshot)
        assertTrue(json.contains("\"app_version\": \"1.5.0\""))
        assertTrue(json.contains("\"vid_pid\": \"28de:1304\""))
        assertTrue(json.contains("\"usb_class\": 3"))
        assertTrue(json.contains("\"interfaces\": 2"))
        assertTrue(json.contains("\"is_steam\": true"))
        assertFalse(json.contains("192.168.1.50"))
        assertFalse(json.contains("Pixel 9"))
        assertFalse(json.contains("/dev/bus/usb"))
    }
}
