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
import androidx.appcompat.app.AppCompatActivity
import org.json.JSONArray
import org.json.JSONObject

/**
 * Standalone native Xerath screen.
 * No hosted AI Studio page, WebView, or AI Studio URL is loaded here.
 * Chat is kept locally until a separately hosted, authenticated AI API is configured.
 */
class XerathWebActivity : AppCompatActivity() {
    private lateinit var historyView: LinearLayout
    private lateinit var scroll: ScrollView
    private lateinit var composer: EditText
    private lateinit var sendButton: Button
    private val history = mutableListOf<Pair<String, String>>()

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        title = "XERATH"
        window.statusBarColor = Color.rgb(13, 15, 20)
        window.navigationBarColor = Color.rgb(13, 15, 20)
        buildUi()
        restoreHistory()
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
            setPadding(0, dp(2), 0, dp(12))
        })
        val notice = TextView(this).apply {
            text = "Native Xerath interface is active. Online AI will connect when a standalone secure AI API is configured. No external AI website is opened."
            textSize = 13f
            setTextColor(Color.rgb(220, 190, 120))
            setBackgroundColor(Color.rgb(35, 38, 46))
            setPadding(dp(12), dp(10), dp(12), dp(10))
        }
        root.addView(notice, LinearLayout.LayoutParams(-1, -2).apply { bottomMargin = dp(10) })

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
        sendButton = Button(this).apply {
            text = "SAVE"
            setTextColor(Color.BLACK)
            setBackgroundTintList(android.content.res.ColorStateList.valueOf(Color.rgb(232, 190, 92)))
            setOnClickListener { saveMessage() }
        }
        row.addView(sendButton, LinearLayout.LayoutParams(-2, -2).apply { leftMargin = dp(8) })
        root.addView(row)
        setContentView(root)
    }

    private fun saveMessage() {
        val message = composer.text.toString().trim()
        if (message.isEmpty()) return
        composer.setText("")
        history.add("user" to message)
        addBubble("YOU", message, true)
        persistHistory()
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
}
