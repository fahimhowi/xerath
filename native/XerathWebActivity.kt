package com.xerath.keyboard.ui

import android.content.Context
import android.graphics.Color
import android.os.Bundle
import android.view.Gravity
import android.view.View
import android.widget.Button
import android.widget.EditText
import android.widget.LinearLayout
import android.widget.ScrollView
import android.widget.TextView
import android.widget.Toast
import androidx.appcompat.app.AppCompatActivity
import com.google.firebase.auth.FirebaseAuth
import com.google.firebase.firestore.FieldValue
import com.google.firebase.firestore.Query
import org.json.JSONArray
import org.json.JSONObject

/** Standalone native Xerath chat with Firebase Authentication and Firestore cloud history. */
class XerathWebActivity : AppCompatActivity() {
    private lateinit var historyView: LinearLayout
    private lateinit var scroll: ScrollView
    private lateinit var composer: EditText
    private lateinit var emailInput: EditText
    private lateinit var passwordInput: EditText
    private lateinit var authStatus: TextView
    private lateinit var authPanel: LinearLayout
    private lateinit var signInButton: Button
    private lateinit var registerButton: Button
    private val history = mutableListOf<Pair<String, String>>()
    private val auth by lazy { XerathFirebase.auth }
    private val db by lazy { XerathFirebase.db }

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        title = "XERATH"
        window.statusBarColor = Color.rgb(13, 15, 20)
        window.navigationBarColor = Color.rgb(13, 15, 20)
        try {
            XerathFirebase.initialize(applicationContext)
        } catch (e: Exception) {
            Toast.makeText(this, "Firebase initialization failed: ${e.localizedMessage}", Toast.LENGTH_LONG).show()
        }
        buildUi()
        restoreHistory()
        refreshAuthState()
    }

    private fun buildUi() {
        val root = LinearLayout(this).apply {
            orientation = LinearLayout.VERTICAL
            setBackgroundColor(Color.rgb(13, 15, 20))
            setPadding(dp(16), dp(14), dp(16), dp(12))
        }
        root.addView(TextView(this).apply {
            text = "XERATH"
            textSize = 25f
            setTextColor(Color.rgb(232, 190, 92))
            typeface = android.graphics.Typeface.DEFAULT_BOLD
        })
        root.addView(TextView(this).apply {
            text = "YOUR OWN ANDROID APP"
            textSize = 12f
            setTextColor(Color.LTGRAY)
            setPadding(0, dp(2), 0, dp(10))
        })

        authPanel = LinearLayout(this).apply {
            orientation = LinearLayout.VERTICAL
            setPadding(dp(10), dp(8), dp(10), dp(8))
            setBackgroundColor(Color.rgb(29, 32, 40))
        }
        authStatus = TextView(this).apply {
            textSize = 13f
            setTextColor(Color.rgb(232, 190, 92))
        }
        authPanel.addView(authStatus)
        emailInput = EditText(this).apply {
            hint = "Email"
            setSingleLine(true)
            setTextColor(Color.WHITE)
            setHintTextColor(Color.GRAY)
        }
        authPanel.addView(emailInput)
        passwordInput = EditText(this).apply {
            hint = "Password (at least 6 characters)"
            setSingleLine(true)
            inputType = 129
            setTextColor(Color.WHITE)
            setHintTextColor(Color.GRAY)
        }
        authPanel.addView(passwordInput)
        val authButtons = LinearLayout(this).apply { orientation = LinearLayout.HORIZONTAL }
        signInButton = Button(this).apply {
            text = "SIGN IN"
            setOnClickListener { signIn() }
        }
        registerButton = Button(this).apply {
            text = "CREATE ACCOUNT"
            setOnClickListener { register() }
        }
        authButtons.addView(signInButton, LinearLayout.LayoutParams(0, -2, 1f))
        authButtons.addView(registerButton, LinearLayout.LayoutParams(0, -2, 1f))
        authPanel.addView(authButtons)
        root.addView(authPanel, LinearLayout.LayoutParams(-1, -2).apply { bottomMargin = dp(10) })

        val notice = TextView(this).apply {
            text = "Native Xerath is active. Chat history is stored on this device and synced to your existing Firebase account when signed in. AI replies need a separately secured API."
            textSize = 12f
            setTextColor(Color.rgb(220, 190, 120))
            setBackgroundColor(Color.rgb(35, 38, 46))
            setPadding(dp(12), dp(9), dp(12), dp(9))
        }
        root.addView(notice, LinearLayout.LayoutParams(-1, -2).apply { bottomMargin = dp(8) })

        scroll = ScrollView(this)
        historyView = LinearLayout(this).apply {
            orientation = LinearLayout.VERTICAL
            setPadding(0, dp(8), 0, dp(8))
        }
        scroll.addView(historyView)
        root.addView(scroll, LinearLayout.LayoutParams(-1, 0, 1f))

        val row = LinearLayout(this).apply {
            orientation = LinearLayout.HORIZONTAL
            gravity = Gravity.CENTER_VERTICAL
        }
        composer = EditText(this).apply {
            hint = "Write a message..."
            setTextColor(Color.WHITE)
            setHintTextColor(Color.GRAY)
            setBackgroundColor(Color.rgb(35, 38, 46))
            setPadding(dp(12), dp(8), dp(12), dp(8))
            maxLines = 4
        }
        row.addView(composer, LinearLayout.LayoutParams(0, -2, 1f))
        val send = Button(this).apply {
            text = "SAVE"
            setTextColor(Color.BLACK)
            setBackgroundTintList(android.content.res.ColorStateList.valueOf(Color.rgb(232, 190, 92)))
            setOnClickListener { saveMessage() }
        }
        row.addView(send, LinearLayout.LayoutParams(-2, -2).apply { leftMargin = dp(8) })
        root.addView(row)
        setContentView(root)
    }

    private fun signIn() {
        val email = emailInput.text.toString().trim()
        val password = passwordInput.text.toString()
        if (email.isBlank() || password.isBlank()) {
            toast("Email and password are required")
            return
        }
        signInButton.isEnabled = false
        auth.signInWithEmailAndPassword(email, password).addOnCompleteListener { task ->
            signInButton.isEnabled = true
            if (task.isSuccessful) {
                val user = auth.currentUser
                user?.reload()?.addOnCompleteListener {
                    refreshAuthState()
                    if (auth.currentUser?.isEmailVerified == true) loadCloudHistory()
                    else toast("Please verify your email first. Use the verification link sent by Firebase.")
                }
            } else toast(task.exception?.localizedMessage ?: "Sign-in failed")
        }
    }

    private fun register() {
        val email = emailInput.text.toString().trim()
        val password = passwordInput.text.toString()
        if (email.isBlank() || password.length < 6) {
            toast("Enter a valid email and a password with at least 6 characters")
            return
        }
        registerButton.isEnabled = false
        auth.createUserWithEmailAndPassword(email, password).addOnCompleteListener { task ->
            registerButton.isEnabled = true
            if (task.isSuccessful) {
                auth.currentUser?.sendEmailVerification()?.addOnCompleteListener { verify ->
                    refreshAuthState()
                    if (verify.isSuccessful) toast("Account created. Verify your email, then sign in.")
                    else toast(verify.exception?.localizedMessage ?: "Verification email could not be sent")
                }
            } else toast(task.exception?.localizedMessage ?: "Account creation failed")
        }
    }

    private fun refreshAuthState() {
        val user = auth.currentUser
        if (user == null) {
            authStatus.text = "Not signed in • Local history only"
            if (::signInButton.isInitialized) {
                signInButton.visibility = View.VISIBLE
                registerButton.visibility = View.VISIBLE
            }
            return
        }
        authStatus.text = if (user.isEmailVerified) "Signed in: ${user.email} • Cloud sync enabled" else
            "Signed in: ${user.email} • Verify email to enable cloud sync"
        emailInput.visibility = View.GONE
        passwordInput.visibility = View.GONE
        signInButton.visibility = View.GONE
        registerButton.text = "SIGN OUT"
        registerButton.setOnClickListener {
            auth.signOut()
            emailInput.visibility = View.VISIBLE
            passwordInput.visibility = View.VISIBLE
            registerButton.text = "CREATE ACCOUNT"
            registerButton.setOnClickListener { register() }
            refreshAuthState()
        }
        if (user.isEmailVerified) loadCloudHistory()
    }

    private fun loadCloudHistory() {
        val uid = auth.currentUser?.takeIf { it.isEmailVerified }?.uid ?: return
        db.collection("users").document(uid).collection("nativeChats")
            .orderBy("createdAt", Query.Direction.ASCENDING).limit(100)
            .get()
            .addOnSuccessListener { snapshot ->
                if (snapshot.isEmpty) return@addOnSuccessListener
                history.clear()
                historyView.removeAllViews()
                snapshot.documents.forEach { doc ->
                    val role = doc.getString("role") ?: return@forEach
                    val content = doc.getString("content") ?: return@forEach
                    if (role == "user" || role == "assistant") {
                        history.add(role to content)
                        addBubble(if (role == "user") "YOU" else "XERATH", content, role == "user")
                    }
                }
                persistHistory()
            }
            .addOnFailureListener { toast("Cloud sync unavailable: ${it.localizedMessage}") }
    }

    private fun saveMessage() {
        val message = composer.text.toString().trim()
        if (message.isEmpty()) return
        composer.setText("")
        history.add("user" to message)
        addBubble("YOU", message, true)
        persistHistory()
        val user = auth.currentUser
        if (user != null && user.isEmailVerified) {
            val data = hashMapOf<String, Any>(
                "role" to "user",
                "content" to message,
                "createdAt" to FieldValue.serverTimestamp()
            )
            db.collection("users").document(user.uid).collection("nativeChats")
                .add(data)
                .addOnFailureListener { toast("Saved locally; cloud sync failed: ${it.localizedMessage}") }
        }
    }

    private fun addBubble(label: String, text: String, user: Boolean) {
        val bubble = TextView(this).apply {
            this.text = "$label\n$text"
            textSize = 15f
            setTextColor(if (user) Color.WHITE else Color.rgb(245, 220, 165))
            setBackgroundColor(if (user) Color.rgb(45, 51, 63) else Color.rgb(31, 34, 42))
            setPadding(dp(13), dp(10), dp(13), dp(10))
        }
        historyView.addView(bubble, LinearLayout.LayoutParams(-1, -2).apply { bottomMargin = dp(9) })
        scroll.post { scroll.fullScroll(View.FOCUS_DOWN) }
    }

    private fun persistHistory() {
        val array = JSONArray()
        history.takeLast(100).forEach { (role, content) ->
            array.put(JSONObject().put("role", role).put("content", content))
        }
        getSharedPreferences("xerath_native_chat", Context.MODE_PRIVATE).edit()
            .putString("messages", array.toString()).apply()
    }

    private fun restoreHistory() {
        try {
            val raw = getSharedPreferences("xerath_native_chat", Context.MODE_PRIVATE)
                .getString("messages", "[]") ?: "[]"
            val array = JSONArray(raw)
            for (i in 0 until array.length()) {
                val item = array.getJSONObject(i)
                val role = item.optString("role")
                val content = item.optString("content")
                if (role == "user" || role == "assistant") {
                    history.add(role to content)
                    addBubble(if (role == "user") "YOU" else "XERATH", content, role == "user")
                }
            }
        } catch (_: Exception) { }
    }

    private fun toast(message: String) = Toast.makeText(this, message, Toast.LENGTH_LONG).show()
    private fun dp(value: Int): Int = (value * resources.displayMetrics.density).toInt()
}
