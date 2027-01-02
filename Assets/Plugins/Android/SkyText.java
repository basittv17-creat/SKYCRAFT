package skycraft.com;

import android.graphics.Paint;
import android.graphics.Bitmap;
import android.graphics.Canvas;
import android.os.Build;
import android.text.Layout;
import android.text.StaticLayout;
import android.text.TextDirectionHeuristics;
import android.text.TextPaint;
import java.util.Locale;

// Only glyph shaping and font fallback use Android. No file or network access.
public final class SkyText {
    private SkyText() {}

    private static TextPaint ink(String language,int size) {
        TextPaint p = new TextPaint(Paint.ANTI_ALIAS_FLAG | Paint.SUBPIXEL_TEXT_FLAG);
        p.setColor(0xffffffff);
        p.setTextSize(size);
        p.setTextLocale(Locale.forLanguageTag(language));
        return p;
    }

    public static boolean readable(String language,String sample) {
        if (Build.VERSION.SDK_INT < 23) return true;
        TextPaint p = ink(language,28);
        for(int i=0; i<sample.length();) {
            int cp = sample.codePointAt(i);
            int end = i + Character.charCount(cp);
            if(Character.isLetterOrDigit(cp) && !p.hasGlyph(sample.substring(i,end))) return false;
            i = end;
        }
        return true;
    }

    public static int[] label(String text,String language,int size,int width,boolean rtl) {
        TextPaint p = ink(language,size);
        int w = Math.max(1,Math.min(width,(int)Math.ceil(Layout.getDesiredWidth(text,p)) + 6));
        // Align the width for the Unity alpha texture.
        w = (w + 3) & ~3;
        StaticLayout layout;
        if (Build.VERSION.SDK_INT >= 23) {
            StaticLayout.Builder b = StaticLayout.Builder.obtain(text,0,text.length(),p,w)
                .setAlignment(Layout.Alignment.ALIGN_CENTER)
                .setTextDirection(rtl ? TextDirectionHeuristics.RTL : TextDirectionHeuristics.LTR)
                .setIncludePad(true).setLineSpacing(1,1.08f);
            if (Build.VERSION.SDK_INT >= 28) b.setUseLineSpacingFromFallbacks(true);
            layout = b.build();
        } else {
            layout = new StaticLayout(text,p,w,Layout.Alignment.ALIGN_CENTER,1.08f,1,true);
        }
        int h = layout.getHeight();
        if (h <= 0 || h > 4096 || w > 4096 || w*h > 2097152) return null;
        Bitmap bitmap = Bitmap.createBitmap(w,h,Bitmap.Config.ARGB_8888);
        try {
            layout.draw(new Canvas(bitmap));
            int[] result = new int[2+w*h];
            result[0]=w;
            result[1]=h;
            bitmap.getPixels(result,2,w,0,0,w,h);
            return result;
        } finally {
            bitmap.recycle();
        }
    }
}
