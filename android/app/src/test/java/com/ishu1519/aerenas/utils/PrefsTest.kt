package com.ishu1519.aerenas.utils

import android.content.Context
import android.content.SharedPreferences
import org.junit.Assert.assertEquals
import org.junit.Assert.assertNotEquals
import org.junit.Assert.assertTrue
import org.junit.Before
import org.junit.Test
import org.mockito.Mock
import org.mockito.Mockito.`when`
import org.mockito.Mockito.anyInt
import org.mockito.Mockito.anyString
import org.mockito.Mockito.mock
import org.mockito.MockitoAnnotations

class PrefsTest {

    @Mock
    private lateinit var mockContext: Context

    @Mock
    private lateinit var mockPrefs: SharedPreferences

    @Mock
    private lateinit var mockEditor: SharedPreferences.Editor

    private lateinit var prefs: Prefs

    @Before
    fun setUp() {
        MockitoAnnotations.openMocks(this)

        `when`(mockContext.getSharedPreferences(anyString(), anyInt())).thenReturn(mockPrefs)
        `when`(mockPrefs.edit()).thenReturn(mockEditor)
        `when`(mockEditor.putString(anyString(), anyString())).thenReturn(mockEditor)
        `when`(mockEditor.putInt(anyString(), anyInt())).thenReturn(mockEditor)
        `when`(mockEditor.putBoolean(anyString(), org.mockito.Mockito.anyBoolean())).thenReturn(mockEditor)

        // Mock that it is already initialized to avoid init block problems
        `when`(mockPrefs.getBoolean("initialized", false)).thenReturn(true)

        prefs = Prefs(mockContext)
    }

    @Test
    fun testRegeneratePassword() {
        // We'll mock the internal getter and setter for password as we care about the returned value
        // The return value of regeneratePassword() should match our criteria.

        val newPassword = prefs.regeneratePassword()

        // Check length
        assertEquals("Password should be 12 characters long", 12, newPassword.length)

        // Check character set (alphanumeric)
        val regex = Regex("^[a-zA-Z0-9]+\$")
        assertTrue("Password should only contain alphanumeric characters", regex.matches(newPassword))
    }

    @Test
    fun testRegeneratePasswordIsRandom() {
        val pass1 = prefs.regeneratePassword()
        val pass2 = prefs.regeneratePassword()

        // While theoretically possible to generate the same password twice,
        // the probability is (1/62)^12 which is essentially 0.
        assertNotEquals("Successive passwords should be different", pass1, pass2)
    }
}
