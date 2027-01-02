package skycraft.com;

import android.app.ActivityManager;
import android.content.Context;
import android.os.Build;
import android.os.PowerManager;
import android.app.GameManager;
import android.os.StatFs;

// No identifiers or permissions. Memory and disk statistics stay in this process.
public final class SkyDevice {
    private SkyDevice() { }

    public static long freeBytes(String path) {
        try { return new StatFs(path).getAvailableBytes(); }
        catch (RuntimeException unavailable) { return -1; }
    }

    public static long[] inspect(Context app,String path) {
        ActivityManager am=(ActivityManager)app.getSystemService(Context.ACTIVITY_SERVICE);
        ActivityManager.MemoryInfo memory=new ActivityManager.MemoryInfo();
        am.getMemoryInfo(memory);
        return new long[]{Build.VERSION.SDK_INT, memory.totalMem>>20, am.isLowRamDevice()?1:0,
            memory.availMem>>20, memory.threshold>>20, freeBytes(path),
            Build.SUPPORTED_64_BIT_ABIS.length>0?1:0};
    }

    public static int[] pressure(Context app,boolean forecast) {
        ActivityManager am=(ActivityManager)app.getSystemService(Context.ACTIVITY_SERVICE);
        ActivityManager.MemoryInfo info=new ActivityManager.MemoryInfo();
        am.getMemoryInfo(info);
        PowerManager pm=(PowerManager)app.getSystemService(Context.POWER_SERVICE);
        int heat=0, headroom=-1;
        boolean saving=pm!=null && pm.isPowerSaveMode();
        if (pm!=null && Build.VERSION.SDK_INT>=29) heat=pm.getCurrentThermalStatus();
        if (forecast && pm!=null && Build.VERSION.SDK_INT>=30) {
            float projected=pm.getThermalHeadroom(10);
            if (!Float.isNaN(projected)) headroom=Math.round(projected*1000);
        }
        if (Build.VERSION.SDK_INT>=31) {
            GameManager games=app.getSystemService(GameManager.class);
            saving|=games!=null && games.getGameMode()==GameManager.GAME_MODE_BATTERY;
        }
        return new int[]{heat,saving?1:0,info.lowMemory?1:0,headroom};
    }
}
