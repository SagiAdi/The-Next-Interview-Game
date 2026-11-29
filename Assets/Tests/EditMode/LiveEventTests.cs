using System;
using NUnit.Framework;

public class LiveEventTests
{
    private static readonly DateTime Now = new DateTime(2026, 11, 25, 12, 0, 0, DateTimeKind.Utc);

    [Test]
    public void A_disabled_event_is_never_active()
    {
        Assert.IsFalse(new LiveEvent { enabled = false }.IsActive(Now));
    }

    [Test]
    public void An_enabled_event_without_a_window_is_active()
    {
        Assert.IsTrue(new LiveEvent { enabled = true }.IsActive(Now));
    }

    [Test]
    public void The_event_is_active_only_inside_its_window()
    {
        var liveEvent = new LiveEvent { enabled = true, startUtc = "2026-11-20T00:00:00Z", endUtc = "2026-12-31T00:00:00Z" };

        Assert.IsTrue(liveEvent.IsActive(Now));
        Assert.IsFalse(liveEvent.IsActive(new DateTime(2026, 11, 19, 23, 59, 0, DateTimeKind.Utc)));
        Assert.IsFalse(liveEvent.IsActive(new DateTime(2026, 12, 31, 0, 0, 0, DateTimeKind.Utc)));
    }

    [Test]
    public void Invalid_json_gives_null()
    {
        Assert.IsNull(LiveConfig.Parse("{ not json"));
        Assert.IsNull(LiveConfig.Parse(""));
    }

    [Test]
    public void Valid_json_is_read_and_missing_fields_stay_neutral()
    {
        LiveConfig config = LiveConfig.Parse("{\"liveEvent\":{\"enabled\":true,\"requiredScoreDelta\":-10}}");

        Assert.IsTrue(config.liveEvent.enabled);
        Assert.AreEqual(-10, config.liveEvent.requiredScoreDelta);
        Assert.AreEqual(1f, config.liveEvent.roundSecondsMultiplier);
    }
}
