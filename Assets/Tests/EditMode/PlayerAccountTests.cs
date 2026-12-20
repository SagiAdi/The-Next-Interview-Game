using NUnit.Framework;

// The account logic (validation, register, login, save after a round) with a fake backend in memory.
public class PlayerAccountTests
{
    private FakeBackend backend;
    private PlayerAccount account;

    [SetUp]
    public void SetUp()
    {
        backend = new FakeBackend();
        account = new PlayerAccount(backend);
    }

    private static RoundSummary Round(bool won, int salary)
    {
        return new RoundSummary { level = 1, levelName = "1  Easy", won = won, salary = salary, goal = 14000, seconds = 60, time = "2026-12-20 10:00:00" };
    }

    [Test]
    public void Names_follow_the_rules_of_unity()
    {
        Assert.AreEqual("", PlayerAccount.ValidateName("dana_k-1"));
        Assert.AreNotEqual("", PlayerAccount.ValidateName("ab"));
        Assert.AreNotEqual("", PlayerAccount.ValidateName(new string('a', 21)));
        Assert.AreNotEqual("", PlayerAccount.ValidateName("dana cohen"));
        Assert.AreNotEqual("", PlayerAccount.ValidateName("דנה123"));
        Assert.AreNotEqual("", PlayerAccount.ValidateName(""));
    }

    [Test]
    public void An_empty_password_is_allowed_and_a_typed_one_needs_all_kinds_of_characters()
    {
        Assert.AreEqual("", PlayerAccount.ValidatePassword(""));
        Assert.AreEqual("", PlayerAccount.ValidatePassword("Abcdef1!x"));
        Assert.AreNotEqual("", PlayerAccount.ValidatePassword("abcdef1!x"), "no capital letter");
        Assert.AreNotEqual("", PlayerAccount.ValidatePassword("ABCDEF1!X"), "no small letter");
        Assert.AreNotEqual("", PlayerAccount.ValidatePassword("Abcdefg!x"), "no digit");
        Assert.AreNotEqual("", PlayerAccount.ValidatePassword("Abcdefg1x"), "no symbol");
        Assert.AreNotEqual("", PlayerAccount.ValidatePassword("Ab1!"), "too short");
        Assert.AreEqual("", PlayerAccount.ValidatePassword(PlayerAccount.QuickPassword), "the fixed password follows the rules itself");
    }

    [Test]
    public void Registering_signs_the_player_in_with_an_empty_profile()
    {
        string problem = account.SignUpAsync("dana", "").GetAwaiter().GetResult();

        Assert.AreEqual("", problem);
        Assert.IsTrue(account.IsSignedIn);
        Assert.AreEqual("dana", account.Username);
        Assert.IsTrue(account.Profile.IsNewPlayer);
        Assert.IsTrue(backend.IsSignedIn);
    }

    [Test]
    public void A_taken_name_and_a_wrong_password_are_refused_with_a_message()
    {
        account.SignUpAsync("dana", "Secret-123").GetAwaiter().GetResult();
        account.SignOut();

        Assert.AreNotEqual("", account.SignUpAsync("dana", "Other-1234").GetAwaiter().GetResult());
        Assert.AreNotEqual("", account.SignInAsync("dana", "Wrong-1234").GetAwaiter().GetResult());
        Assert.IsFalse(account.IsSignedIn);
        Assert.AreEqual("", account.SignInAsync("dana", "Secret-123").GetAwaiter().GetResult());
        Assert.IsTrue(account.IsSignedIn);
    }

    [Test]
    public void Invalid_input_is_refused_before_the_backend_is_called()
    {
        Assert.AreNotEqual("", account.SignInAsync("x", "").GetAwaiter().GetResult());
        Assert.AreNotEqual("", account.SignUpAsync("dana", "weak").GetAwaiter().GetResult());
        Assert.IsFalse(backend.IsSignedIn);
    }

    [Test]
    public void A_finished_round_is_saved_and_the_next_login_loads_it()
    {
        account.SignUpAsync("dana", "").GetAwaiter().GetResult();
        account.RecordRoundAsync(Round(true, 14000)).GetAwaiter().GetResult();
        Assert.AreEqual("Progress saved to your account.", account.SaveStatus);

        account.SignOut();
        account.SignInAsync("dana", "").GetAwaiter().GetResult();

        Assert.AreEqual(1, account.Profile.Rounds);
        Assert.AreEqual(14000, account.Profile.BestSalary(1));
        Assert.AreEqual(1, account.Profile.WinsIn(1));
        Assert.IsFalse(account.Profile.IsNewPlayer);
    }

    [Test]
    public void Two_players_keep_separate_data()
    {
        account.SignUpAsync("dana", "").GetAwaiter().GetResult();
        account.RecordRoundAsync(Round(true, 14000)).GetAwaiter().GetResult();
        account.SignOut();
        account.SignUpAsync("avi", "").GetAwaiter().GetResult();

        Assert.IsTrue(account.Profile.IsNewPlayer);
        Assert.AreEqual(0, account.Profile.BestSalary(1));
    }

    [Test]
    public void A_guest_is_never_saved()
    {
        account.PlayAsGuest();
        account.RecordRoundAsync(Round(true, 14000)).GetAwaiter().GetResult();

        Assert.AreEqual(PlayerAccount.AccountState.Guest, account.State);
        Assert.AreEqual(0, backend.SaveCount);
        Assert.AreEqual(0, account.Profile.Rounds);
    }

    [Test]
    public void A_failed_save_shows_a_message_and_does_not_throw()
    {
        account.SignUpAsync("dana", "").GetAwaiter().GetResult();
        backend.FailSave = true;

        Assert.DoesNotThrow(() => account.RecordRoundAsync(Round(false, 0)).GetAwaiter().GetResult());
        StringAssert.StartsWith("Could not save", account.SaveStatus);
        Assert.IsTrue(account.IsSignedIn, "the player stays in the game");
    }

    [Test]
    public void If_the_saved_data_cannot_be_loaded_the_login_is_cancelled_so_nothing_is_overwritten()
    {
        account.SignUpAsync("dana", "").GetAwaiter().GetResult();
        account.RecordRoundAsync(Round(true, 14000)).GetAwaiter().GetResult();
        account.SignOut();

        backend.FailLoad = true;
        string problem = account.SignInAsync("dana", "").GetAwaiter().GetResult();
        backend.FailLoad = false;

        Assert.AreNotEqual("", problem);
        Assert.IsFalse(account.IsSignedIn);
        Assert.AreEqual("1", backend.SavedFor("dana")[PlayerProfile.RoundsKey], "the saved data is untouched");
    }

    [Test]
    public void Signing_out_returns_to_the_start_state()
    {
        account.SignUpAsync("dana", "").GetAwaiter().GetResult();
        account.SignOut();

        Assert.AreEqual(PlayerAccount.AccountState.SignedOut, account.State);
        Assert.IsFalse(account.HasChosen);
        Assert.AreEqual("", account.Username);
    }
}
