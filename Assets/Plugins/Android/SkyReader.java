package skycraft.com;

import android.app.Activity;
import android.os.Bundle;
import android.os.Build;
import android.speech.tts.TextToSpeech;
import android.speech.tts.Voice;
import java.util.Locale;
import java.util.Set;

// Optional read-aloud. Only an installed offline voice is eligible.
// The interface never requests voice data or launches an installer.
public final class SkyReader {
    private TextToSpeech engine;
    private Voice voice;
    private String language;
    private volatile int status;
    private volatile boolean closed;

    public SkyReader(Activity activity, String tag) {
        language = tag;
        if (Build.VERSION.SDK_INT < 21) { status = -1; return; }
        activity.runOnUiThread(() -> {
            synchronized (this) {
                if (closed) return;
                try {
                    engine = new TextToSpeech(activity.getApplicationContext(),
                        result -> activity.runOnUiThread(() -> select(result)));
                } catch (RuntimeException unavailable) { status = -1; }
            }
        });
    }

    private synchronized void select(int result) {
        if (closed || engine == null || result != TextToSpeech.SUCCESS) { status = -1; return; }
        try {
            Locale wanted = Locale.forLanguageTag(language);
            Set<Voice> installed = engine.getVoices();
            if (installed != null) for (Voice v : installed) {
                if (v.isNetworkConnectionRequired() ||
                    !v.getLocale().getLanguage().equals(wanted.getLanguage())) continue;
                if (v.getFeatures()!=null && v.getFeatures().contains(
                    TextToSpeech.Engine.KEY_FEATURE_NOT_INSTALLED)) continue;
                if (voice == null || v.getLocale().equals(wanted)) voice = v;
                if (v.getLocale().equals(wanted)) break;
            }
            status = voice != null && engine.setVoice(voice)==TextToSpeech.SUCCESS ? 1 : -1;
        } catch (RuntimeException unavailable) { status = -1; }
    }

    public int state() { return status; }

    public synchronized void read(String message,float level) {
        if (status != 1 || closed || level<=0 || message==null) return;
        try {
            Voice current = engine.getVoice();
            if (current==null || current.isNetworkConnectionRequired() || !current.equals(voice)) return;
            Bundle options=new Bundle();
            options.putFloat(TextToSpeech.Engine.KEY_PARAM_VOLUME,Math.min(1f,level));
            if (engine.speak(message,TextToSpeech.QUEUE_FLUSH,options,"sky")==TextToSpeech.ERROR)
                status=-1;
        } catch (RuntimeException unavailable) { status=-1; }
    }

    public synchronized void stop() {
        if (engine!=null) engine.stop();
    }

    public synchronized void close() {
        closed=true;
        status=-1;
        if (engine!=null) { engine.stop(); engine.shutdown(); engine=null; }
    }
}
