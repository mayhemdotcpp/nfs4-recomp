using RecompOne.Runtime;

namespace Nfs4Port.Patches;

public static class RumblePatch
{
    private static int _lastVBlank = -1;

    // Force_Vbl times the rumble pulses by counting its own calls. The runtime also raises the
    // vblank interrupt for every presented frame, so without this the pulses run faster than 60 Hz.
    public static bool NewVBlank()
    {
        var count = Interrupts.VBlankCount;
        if (count == _lastVBlank) return false;
        _lastVBlank = count;
        return true;
    }
}
