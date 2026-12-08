package com.xerath.keyboard.ui

import android.content.Context
import com.google.firebase.FirebaseApp
import com.google.firebase.FirebaseOptions
import com.google.firebase.auth.FirebaseAuth
import com.google.firebase.firestore.FirebaseFirestore

/**
 * Uses the existing Xerath Firebase project. These values are public Firebase client
 * configuration, not server credentials. Never place a Gemini/API secret in this APK.
 */
object XerathFirebase {
    private const val PROJECT_ID = "gen-lang-client-0415434603"
    private const val APPLICATION_ID = "1:927842523180:android:3db21f37055ab6b9045989"
    private const val API_KEY = "AIzaSyAueukOPSG74Vz-FFLNsGGmJ56KCxDuYOM"
    private const val STORAGE_BUCKET = "gen-lang-client-0415434603.firebasestorage.app"
    private const val DATABASE_ID = "ai-studio-xerathkeyboard-0d597f04-8adc-419b-81c9-4fd54ed06dd2"

    lateinit var auth: FirebaseAuth
        private set
    lateinit var db: FirebaseFirestore
        private set

    fun initialize(context: Context) {
        val app = FirebaseApp.getApps(context).firstOrNull { it.name == "xerath-native" }
            ?: FirebaseApp.initializeApp(
                context,
                FirebaseOptions.Builder()
                    .setApplicationId(APPLICATION_ID)
                    .setApiKey(API_KEY)
                    .setProjectId(PROJECT_ID)
                    .setStorageBucket(STORAGE_BUCKET)
                    .build(),
                "xerath-native"
            )
        auth = FirebaseAuth.getInstance(app)
        db = FirebaseFirestore.getInstance(app, DATABASE_ID)
    }
}
