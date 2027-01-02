package skycraft.com;

import android.app.ActivityManager;
import android.content.Context;
import android.os.Build;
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
}
