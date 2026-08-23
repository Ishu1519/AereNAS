package com.ishu1519.aerenas.server

import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Before
import org.junit.Test
import java.util.Base64

class WebDavServerTest {

    private lateinit var server: WebDavServer

    @Before
    fun setUp() {
        // Initialize with dummy values
        server = WebDavServer(
            port = 8080,
            rootPath = "/",
            username = "testuser",
            password = "testpassword",
            onTransferUpdate = { _, _ -> },
            onConnectionEvent = { _ -> }
        )
    }

    private fun callIsAuthorized(authHeader: String?): Boolean {
        val method = WebDavServer::class.java.getDeclaredMethod("isAuthorized", String::class.java)
        method.isAccessible = true
        return method.invoke(server, authHeader) as Boolean
    }

    @Test
    fun isAuthorized_returnsTrue_forValidCredentials() {
        val credentials = "testuser:testpassword"
        val encoded = Base64.getEncoder().encodeToString(credentials.toByteArray())
        val authHeader = "Basic $encoded"

        assertTrue(callIsAuthorized(authHeader))
    }

    @Test
    fun isAuthorized_returnsFalse_forInvalidUsername() {
        val credentials = "wronguser:testpassword"
        val encoded = Base64.getEncoder().encodeToString(credentials.toByteArray())
        val authHeader = "Basic $encoded"

        assertFalse(callIsAuthorized(authHeader))
    }

    @Test
    fun isAuthorized_returnsFalse_forInvalidPassword() {
        val credentials = "testuser:wrongpassword"
        val encoded = Base64.getEncoder().encodeToString(credentials.toByteArray())
        val authHeader = "Basic $encoded"

        assertFalse(callIsAuthorized(authHeader))
    }

    @Test
    fun isAuthorized_returnsFalse_forNullHeader() {
        assertFalse(callIsAuthorized(null))
    }

    @Test
    fun isAuthorized_returnsFalse_forNonBasicAuth() {
        val credentials = "testuser:testpassword"
        val encoded = Base64.getEncoder().encodeToString(credentials.toByteArray())
        val authHeader = "Bearer $encoded"

        assertFalse(callIsAuthorized(authHeader))
    }

    @Test
    fun isAuthorized_returnsFalse_forMalformedHeaderWithoutColon() {
        val credentials = "testusertestpassword"
        val encoded = Base64.getEncoder().encodeToString(credentials.toByteArray())
        val authHeader = "Basic $encoded"

        assertFalse(callIsAuthorized(authHeader))
    }

    @Test(expected = java.lang.reflect.InvocationTargetException::class)
    fun isAuthorized_throws_forInvalidBase64() {
        val authHeader = "Basic invalid-base64-!@#"
        callIsAuthorized(authHeader)
    }
}
