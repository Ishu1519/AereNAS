package com.ishu1519.aerenas

import org.junit.Test
import org.junit.runner.RunWith
import org.robolectric.RobolectricTestRunner
import com.ishu1519.aerenas.utils.QrUtils

@RunWith(RobolectricTestRunner::class)
class QrUtilsTest {
    @Test
    fun benchmarkQr() {
        // warm up
        QrUtils.generateQr("127.0.0.1", 8080, "admin", "admin", 1024)

        val start = System.currentTimeMillis()
        for (i in 1..200) {
            QrUtils.generateQr("127.0.0.1", 8080, "admin", "admin", 1024)
        }
        val end = System.currentTimeMillis()
        println("BENCHMARK_RESULT: ${end - start} ms for 200 QR generations")
    }
}
