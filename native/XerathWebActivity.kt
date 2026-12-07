package com.xerath.keyboard.ui

import android.annotation.SuppressLint
import android.content.Context
import android.graphics.Color
import android.os.Bundle
import android.view.Gravity
import android.view.View
import android.webkit.WebResourceRequest
import android.webkit.WebView
import android.webkit.WebViewClient
import android.widget.Button
import android.widget.EditText
import android.widget.LinearLayout
import android.widget.ScrollView
import android.widget.TextView
import android.widget.Toast
import androidx.appcompat.app.AppCompatActivity
import org.json.JSONArray
import org.json.JSONObject
import org.json.JSONTokener

/** Native Xerath chat screen. The invisible WebView is only a same-origin transport
 * to the existing AI Studio backend; no hosted website UI is shown to the user. */
class XerathWebActivity : AppCompatActivity() {
    private lateinit var historyView: LinearLayout
    private lateinit var scroll: ScrollView
    private lateinit var composer: EditText
    private lateinit var sendButton: Button
    private lateinit var transport: WebView
    private val history = mutableListOf<Pair<String, String>>()
    private var backendReady = false
    private var sending = false

    @SuppressLint("SetJavaScriptEnabled")
    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        title = "XERATH AI"
        window.statusBarColor = Color.rgb(13, 15, 20)
        window.navigationBarColor = Color.rgb(13, 15, 20)
        buildUi()
        restoreHistory()

        transport = WebView(this).apply {
            alpha = 0f
            isFocusable = false
            settings.javaScriptEnabled = true
            settings.domStorageEnabled = true
            settings.allowFileAccess = false
            settings.allowContentAccess = false
            settings.javaScriptCanOpenWindowsAutomatically = false
            settings.setSupportMultipleWindows(false)
            webViewClient = object : WebViewClient() {
                override fun shouldOverrideUrlLoading(view: WebView, request: WebResourceRequest): Boolean =
                    request.url.host != "ai.studio"

                override fun onPageFinished(view: WebView, url: String) {
                    backendReady = url.startsWith("https://ai.studio/")
                    if (backendReady) Toast.makeText(this@XerathWebActivity, "XERATH AI ready", Toast.LENGTH_SHORT).show()
                }
            }
            loadUrl("https://ai.studio/apps/0d597f04-8adc-419b-81c9-4fd54ed06dd2")
        }
        (findViewById<LinearLayout>(android.R.id.content).getChildAt(0) as LinearLayout)
            .addView(transport, LinearLayout.LayoutParams(1, 1))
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
            text = "AI ASSISTANT  ·  Native Android"
            textSize = 12f
            setTextColor(Color.LTGRAY)
            setPadding(0, dp(2), 0, dp(12))
        })
        scroll = ScrollView(this)
        historyView = LinearLayout(this).apply {
            orientation = LinearLayout.VERTICAL
            setPadding(0, dp(8), 0, dp(8))
        }
        scroll.addView(historyView)
        root.addView(scroll, LinearLayout.LayoutParams(-1, 0, 1f))
        val row = LinearLayout(this).apply { orientation = LinearLayout.HORIZONTAL; gravity = Gravity.CENTER_VERTICAL }
        composer = EditText(this).apply {
            hint = "Message XERATH..."
            setTextColor(Color.WHITE)
            setHintTextColor(Color.GRAY)
            setBackgroundColor(Color.rgb(35, 38, 46))
            setPadding(dp(12), dp(8), dp(12), dp(8))
            maxLines = 4
        }
        row.addView(composer, LinearLayout.LayoutParams(0, -2, 1f))
        sendButton = Button(this).apply {
            text = "SEND"
            setTextColor(Color.BLACK)
            setBackgroundTintList(android.content.res.ColorStateList.valueOf(Color.rgb(232, 190, 92)))
            setOnClickListener { sendMessage() }
        }
        row.addView(sendButton, LinearLayout.LayoutParams(-2, -2).apply { leftMargin = dp(8) })
        root.addView(row)
        setContentView(root)
    }

    private fun sendMessage() {
        val prompt = composer.text.toString().trim()
        if (prompt.isEmpty() || sending) return
        composer.setText("")
        history.add("user" to prompt)
        addBubble("YOU", prompt, true)
        persistHistory()
        if (!backendReady) {
            addBubble("XERATH", "AI connection is starting. Please wait a moment and send again.", false)
            return
        }
        sending = true
        sendButton.isEnabled = false
        val messages = JSONArray()
        history.takeLast(10).forEach { (role, content) ->
            messages.put(JSONObject().put("role", role).put("content", content))
        }
        val body = JSONObject().put("messages", messages).toString()
        val jsBody = JSONObject.quote(body)
        val js = "(async()=>{try{const r=await fetch('/api/ai/chat',{method:'POST',credentials:'include',headers:{'Content-Type':'application/json'},body:$jsBody});const d=await r.json();return JSON.stringify({ok:r.ok,data:d});}catch(e){return JSON.stringify({ok:false,data:{error:String(e)}});}})()"
        transport.evaluateJavascript(js) { value ->
            runOnUiThread {
                sending = false
                sendButton.isEnabled = true
                try {
                    val encoded = JSONTokener(value ?: "null").nextValue() as? String
                    val result = JSONObject(encoded ?: "{}")
                    val data = result.optJSONObject("data") ?: JSONObject()
                    val answer = if (result.optBoolean("ok")) data.optString("reply")
                        else "AI service unavailable: " + data.optString("error", "Please try again.")
                    val reply = answer.ifBlank { "No response received. Please try again." }
                    history.add("assistant" to reply)
                    addBubble("XERATH", reply, false)
                    persistHistory()
                } catch (_: Exception) {
                    addBubble("XERATH", "Could not read the AI response. Please try again.", false)
                }
            }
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

    private fun dp(value: Int): Int = (value * resources.displayMetrics.density).toInt()

    override fun onDestroy() {
        if (::transport.isInitialized) transport.destroy()
        super.onDestroy()
    }
}
