using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using Spectre.Console;

namespace Hinga_Final
{
    public abstract class User
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
        public bool IsApproved { get; set; }
        public bool IsProtected { get; set; }

        protected User(string username, string password, string role, bool isApproved, bool isProtected = false)
        {
            Username = username;
            Password = password;
            Role = role;
            IsApproved = isApproved;
            IsProtected = isProtected;
        }
    }

    public class AdminUser : User
    {
        public AdminUser(string username, string password, bool isApproved = true, bool isProtected = false)
            : base(username, password, "Admin (ProgDev)", isApproved, isProtected) { }
    }

    public class ProfessionalUser : User
    {
        public ProfessionalUser(string username, string password, bool isApproved = false, bool isProtected = false)
            : base(username, password, "Professional", isApproved, isProtected) { }
    }

    public class GuestUser : User
    {
        public GuestUser(string username, string password, bool isApproved = true, bool isProtected = false)
            : base(username, password, "Guest", isApproved, isProtected) { }
    }

    public abstract class WellnessRecord
    {
        public string DateLogged { get; set; }
        public string Username { get; set; }
        public bool IsLockedArchive { get; set; }

        protected WellnessRecord(string username, string date, bool isLockedArchive = false)
        {
            Username = username;
            DateLogged = date;
            IsLockedArchive = isLockedArchive;
        }

        public abstract void DisplayRecord();
    }

    public class MoodRecord : WellnessRecord
    {
        public string Emotion { get; set; }
        public string Note { get; set; }

        public MoodRecord(string username, string date, string emotion, string note, bool isLockedArchive = false)
            : base(username, date, isLockedArchive)
        {
            Emotion = emotion;
            Note = note;
        }

        public override void DisplayRecord()
        {
            string noteText = string.IsNullOrWhiteSpace(Note) ? "No note added" : Note;
            string lockBadge = IsLockedArchive ? " • [red]🔒 LOCKED[/]" : " • [green]✨ NEW[/]";
            var panel = new Panel($"[bold white]💭 Mood:[/] [cyan]{Markup.Escape(Emotion)}[/]\n[bold white]📝 Note:[/] [grey]{Markup.Escape(noteText)}[/]")
                .Header($"[yellow]📅 {Markup.Escape(DateLogged)}[/] • [green]🌱 {Markup.Escape(Username)}[/]{lockBadge}")
                .Border(BoxBorder.Rounded)
                .BorderColor(IsLockedArchive ? Color.Yellow : Color.Grey)
                .Padding(1, 0);
            AnsiConsole.Write(Align.Center(panel));
        }
    }

    public class JournalEntry : WellnessRecord
    {
        public string Content { get; set; }

        public JournalEntry(string username, string date, string content, bool isLockedArchive = false)
            : base(username, date, isLockedArchive)
        {
            Content = content;
        }

        public override void DisplayRecord()
        {
            string lockBadge = IsLockedArchive ? " • [red]🔒 LOCKED[/]" : " • [green]✨ NEW[/]";
            var panel = new Panel($"[white]\"{Markup.Escape(Content)}\"[/]")
                .Header($"[yellow]📅 {Markup.Escape(DateLogged)}[/] • [cyan]📖 {Markup.Escape(Username)}[/]{lockBadge}")
                .Border(BoxBorder.Rounded)
                .BorderColor(IsLockedArchive ? Color.Yellow : Color.Cyan1)
                .Padding(1, 0);
            AnsiConsole.Write(Align.Center(panel));
        }
    }

    public class CopingTip
    {
        public string Author { get; set; }
        public string Tip { get; set; }
        public bool IsLockedArchive { get; set; }

        public CopingTip(string author, string tip, bool isLockedArchive = false)
        {
            Author = author;
            Tip = tip;
            IsLockedArchive = isLockedArchive;
        }
    }

    public class ProfessionalAdvice
    {
        public string ProfessionalName { get; set; }
        public string TargetGuest { get; set; }
        public string DateGiven { get; set; }
        public string AdviceText { get; set; }
        public bool IsLockedArchive { get; set; }

        public ProfessionalAdvice(string professionalName, string targetGuest, string dateGiven, string adviceText, bool isLockedArchive = false)
        {
            ProfessionalName = professionalName;
            TargetGuest = targetGuest;
            DateGiven = dateGiven;
            AdviceText = adviceText;
            IsLockedArchive = isLockedArchive;
        }
    }

    public class UserFeedback
    {
        public string Username { get; set; }
        public string DateSubmitted { get; set; }
        public string Category { get; set; }
        public string Message { get; set; }
        public string Status { get; set; }
        public bool IsLockedArchive { get; set; }

        public UserFeedback(string username, string dateSubmitted, string category, string message, string status = "Pending", bool isLockedArchive = false)
        {
            Username = username;
            DateSubmitted = dateSubmitted;
            Category = category;
            Message = message;
            Status = status;
            IsLockedArchive = isLockedArchive;
        }
    }

    public class PrivateMessage
    {
        public string Sender { get; set; }
        public string SenderRole { get; set; }
        public string Receiver { get; set; }
        public string DateSent { get; set; }
        public string Content { get; set; }
        public bool IsLockedArchive { get; set; }

        public PrivateMessage(string sender, string senderRole, string receiver, string dateSent, string content, bool isLockedArchive = false)
        {
            Sender = sender;
            SenderRole = senderRole;
            Receiver = receiver;
            DateSent = dateSent;
            Content = content;
            IsLockedArchive = isLockedArchive;
        }
    }

    public class FreedomWallPost
    {
        public string PostId { get; set; }
        public string ParentId { get; set; }
        public string Author { get; set; }
        public string AuthorRole { get; set; }
        public string DatePosted { get; set; }
        public string Content { get; set; }
        public bool IsLockedArchive { get; set; }

        public FreedomWallPost(string postId, string parentId, string author, string authorRole, string datePosted, string content, bool isLockedArchive = false)
        {
            PostId = postId;
            ParentId = parentId;
            Author = author;
            AuthorRole = authorRole;
            DatePosted = datePosted;
            Content = content;
            IsLockedArchive = isLockedArchive;
        }
    }

    public class Program
    {
        private static readonly List<User> systemUsers = new List<User>();
        private static readonly List<MoodRecord> moodHistory = new List<MoodRecord>();
        private static readonly List<JournalEntry> journalHistory = new List<JournalEntry>();
        private static readonly List<CopingTip> communityTips = new List<CopingTip>();
        private static readonly List<ProfessionalAdvice> clinicalAdviceList = new List<ProfessionalAdvice>();
        private static readonly List<UserFeedback> feedbackList = new List<UserFeedback>();
        private static readonly List<PrivateMessage> privateMessages = new List<PrivateMessage>();
        private static readonly List<FreedomWallPost> freedomWallPosts = new List<FreedomWallPost>();

        private const string USERS_FILE = "users.txt";
        private const string MOOD_FILE = "moods.txt";
        private const string JOURNAL_FILE = "journals.txt";
        private const string TIPS_FILE = "coping_tips.txt";
        private const string ADVICE_FILE = "clinical_advice.txt";
        private const string FEEDBACK_FILE = "feedback.txt";
        private const string PRIVATE_CHAT_FILE = "private_messages.txt";
        private const string FREEDOM_WALL_FILE = "freedom_wall.txt";
        private const string ARCHIVE_STATE_FILE = "archive_lock.cfg";

        private static readonly string[] ALL_FILES =
        {
            USERS_FILE, MOOD_FILE, JOURNAL_FILE, TIPS_FILE, ADVICE_FILE, FEEDBACK_FILE, PRIVATE_CHAT_FILE, FREEDOM_WALL_FILE
        };

        private static readonly Dictionary<string, FileStream> activeFileLocks = new Dictionary<string, FileStream>();
        private static bool isThreeYearArchiveLocked = true;

        public static User CurrentSessionUser = null;

        private static string lastHeaderTitle = "";
        private static Action lastHeaderBody = null;

        private static bool IsProgDev()
        {
            return CurrentSessionUser != null &&
                   CurrentSessionUser.Username.Equals("progdev", StringComparison.OrdinalIgnoreCase);
        }

        private static void LoadArchiveLockState()
        {
            try
            {
                if (File.Exists(ARCHIVE_STATE_FILE))
                {
                    string state = File.ReadAllText(ARCHIVE_STATE_FILE).Trim();
                    isThreeYearArchiveLocked = !state.Equals("UNLOCKED", StringComparison.OrdinalIgnoreCase);
                    return;
                }
            }
            catch { }

            isThreeYearArchiveLocked = true;
        }

        private static void SaveArchiveLockState()
        {
            try
            {
                File.WriteAllText(ARCHIVE_STATE_FILE, isThreeYearArchiveLocked ? "LOCKED" : "UNLOCKED");
            }
            catch { }
        }

        private static IEnumerable<string> GetAllTxtFiles()
        {
            var discovered = new List<string>(ALL_FILES);

            try
            {
                string[] diskTxtFiles = Directory.GetFiles(Directory.GetCurrentDirectory(), "*.txt");
                foreach (string fullPath in diskTxtFiles)
                {
                    string fileName = Path.GetFileName(fullPath);
                    if (!string.IsNullOrWhiteSpace(fileName))
                    {
                        discovered.Add(fileName);
                    }
                }
            }
            catch { }

            return discovered.Distinct(StringComparer.OrdinalIgnoreCase);
        }

        private static void LockAllFiles()
        {
            foreach (string file in GetAllTxtFiles())
            {
                try
                {
                    if (!File.Exists(file))
                    {
                        File.WriteAllText(file, string.Empty);
                    }

                    File.SetAttributes(file, FileAttributes.ReadOnly);

                    if (!activeFileLocks.ContainsKey(file))
                    {
                        FileStream fs = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.None);
                        activeFileLocks[file] = fs;
                    }
                }
                catch { }
            }
        }

        private static void UnlockAllFilesForWrite()
        {
            foreach (var kvp in activeFileLocks)
            {
                try { kvp.Value.Dispose(); } catch { }
            }
            activeFileLocks.Clear();

            foreach (string file in GetAllTxtFiles())
            {
                if (File.Exists(file))
                {
                    try { File.SetAttributes(file, FileAttributes.Normal); } catch { }
                }
            }
        }

        private static string Sanitize(string text)
        {
            if (string.IsNullOrEmpty(text)) return "";
            return text.Replace("|", "/").Replace("\r", " ").Replace("\n", " ").Trim();
        }

        private static void SaveData()
        {
            try
            {
                UnlockAllFilesForWrite();

                File.WriteAllLines(USERS_FILE, systemUsers.Select(u =>
                    $"{Sanitize(u.Username)}|{Sanitize(u.Password)}|{Sanitize(u.Role)}|{u.IsApproved}|{(u.IsProtected ? "LOCKED" : "EDITABLE")}"));

                File.WriteAllLines(MOOD_FILE, moodHistory.Select(m =>
                    $"{Sanitize(m.Username)}|{Sanitize(m.DateLogged)}|{Sanitize(m.Emotion)}|{Sanitize(m.Note)}|{(m.IsLockedArchive ? "LOCKED" : "EDITABLE")}"));

                File.WriteAllLines(JOURNAL_FILE, journalHistory.Select(j =>
                    $"{Sanitize(j.Username)}|{Sanitize(j.DateLogged)}|{Sanitize(j.Content)}|{(j.IsLockedArchive ? "LOCKED" : "EDITABLE")}"));

                File.WriteAllLines(TIPS_FILE, communityTips.Select(t =>
                    $"{Sanitize(t.Author)}|{Sanitize(t.Tip)}|{(t.IsLockedArchive ? "LOCKED" : "EDITABLE")}"));

                File.WriteAllLines(ADVICE_FILE, clinicalAdviceList.Select(a =>
                    $"{Sanitize(a.ProfessionalName)}|{Sanitize(a.TargetGuest)}|{Sanitize(a.DateGiven)}|{Sanitize(a.AdviceText)}|{(a.IsLockedArchive ? "LOCKED" : "EDITABLE")}"));

                File.WriteAllLines(FEEDBACK_FILE, feedbackList.Select(f =>
                    $"{Sanitize(f.Username)}|{Sanitize(f.DateSubmitted)}|{Sanitize(f.Category)}|{Sanitize(f.Message)}|{Sanitize(f.Status)}|{(f.IsLockedArchive ? "LOCKED" : "EDITABLE")}"));

                File.WriteAllLines(PRIVATE_CHAT_FILE, privateMessages.Select(pm =>
                    $"{Sanitize(pm.Sender)}|{Sanitize(pm.SenderRole)}|{Sanitize(pm.Receiver)}|{Sanitize(pm.DateSent)}|{Sanitize(pm.Content)}|{(pm.IsLockedArchive ? "LOCKED" : "EDITABLE")}"));

                File.WriteAllLines(FREEDOM_WALL_FILE, freedomWallPosts.Select(fw =>
                    $"{Sanitize(fw.PostId)}|{Sanitize(fw.ParentId)}|{Sanitize(fw.Author)}|{Sanitize(fw.AuthorRole)}|{Sanitize(fw.DatePosted)}|{Sanitize(fw.Content)}|{(fw.IsLockedArchive ? "LOCKED" : "EDITABLE")}"));
            }
            catch (Exception ex)
            {
                WriteCenteredMarkup($"[red]⚠️ Save error: {Markup.Escape(ex.Message)}[/]");
            }
            finally
            {
                LockAllFiles();
            }
        }

        private static void LoadData()
        {
            LoadArchiveLockState();

            systemUsers.Clear();
            moodHistory.Clear();
            journalHistory.Clear();
            communityTips.Clear();
            clinicalAdviceList.Clear();
            feedbackList.Clear();
            privateMessages.Clear();
            freedomWallPosts.Clear();

            if (File.Exists(USERS_FILE))
            {
                foreach (string line in File.ReadAllLines(USERS_FILE))
                {
                    string[] parts = line.Split('|');
                    if (parts.Length >= 3)
                    {
                        bool isApproved = true;
                        if (parts.Length >= 4) bool.TryParse(parts[3], out isApproved);
                        bool isProtected = parts.Length >= 5 && parts[4].Equals("LOCKED", StringComparison.OrdinalIgnoreCase);

                        if (parts[2].Contains("Admin")) systemUsers.Add(new AdminUser(parts[0], parts[1], isApproved, isProtected));
                        else if (parts[2].Contains("Professional") || parts[2].Contains("Psychologist"))
                            systemUsers.Add(new ProfessionalUser(parts[0], parts[1], isApproved, isProtected));
                        else systemUsers.Add(new GuestUser(parts[0], parts[1], isApproved, isProtected));
                    }
                }
            }

            if (File.Exists(MOOD_FILE))
            {
                foreach (string line in File.ReadAllLines(MOOD_FILE))
                {
                    string[] parts = line.Split('|');
                    if (parts.Length >= 4)
                    {
                        bool isLocked = parts.Length >= 5 && parts[4].Equals("LOCKED", StringComparison.OrdinalIgnoreCase);
                        moodHistory.Add(new MoodRecord(parts[0], parts[1], parts[2], parts[3], isLocked));
                    }
                }
            }

            if (File.Exists(JOURNAL_FILE))
            {
                foreach (string line in File.ReadAllLines(JOURNAL_FILE))
                {
                    string[] parts = line.Split('|');
                    if (parts.Length >= 3)
                    {
                        bool isLocked = parts.Length >= 4 && parts[3].Equals("LOCKED", StringComparison.OrdinalIgnoreCase);
                        journalHistory.Add(new JournalEntry(parts[0], parts[1], parts[2], isLocked));
                    }
                }
            }

            if (File.Exists(TIPS_FILE))
            {
                foreach (string line in File.ReadAllLines(TIPS_FILE))
                {
                    string[] parts = line.Split('|');
                    if (parts.Length >= 2)
                    {
                        bool isLocked = parts.Length >= 3 && parts[2].Equals("LOCKED", StringComparison.OrdinalIgnoreCase);
                        communityTips.Add(new CopingTip(parts[0], parts[1], isLocked));
                    }
                }
            }

            if (File.Exists(ADVICE_FILE))
            {
                foreach (string line in File.ReadAllLines(ADVICE_FILE))
                {
                    string[] parts = line.Split('|');
                    if (parts.Length >= 4)
                    {
                        bool isLocked = parts.Length >= 5 && parts[4].Equals("LOCKED", StringComparison.OrdinalIgnoreCase);
                        clinicalAdviceList.Add(new ProfessionalAdvice(parts[0], parts[1], parts[2], parts[3], isLocked));
                    }
                }
            }

            if (File.Exists(FEEDBACK_FILE))
            {
                foreach (string line in File.ReadAllLines(FEEDBACK_FILE))
                {
                    string[] parts = line.Split('|');
                    if (parts.Length >= 5)
                    {
                        bool isLocked = parts.Length >= 6 && parts[5].Equals("LOCKED", StringComparison.OrdinalIgnoreCase);
                        feedbackList.Add(new UserFeedback(parts[0], parts[1], parts[2], parts[3], parts[4], isLocked));
                    }
                }
            }

            if (File.Exists(PRIVATE_CHAT_FILE))
            {
                foreach (string line in File.ReadAllLines(PRIVATE_CHAT_FILE))
                {
                    string[] parts = line.Split('|');
                    if (parts.Length >= 5)
                    {
                        bool isLocked = parts.Length >= 6 && parts[5].Equals("LOCKED", StringComparison.OrdinalIgnoreCase);
                        privateMessages.Add(new PrivateMessage(parts[0], parts[1], parts[2], parts[3], parts[4], isLocked));
                    }
                }
            }

            if (File.Exists(FREEDOM_WALL_FILE))
            {
                foreach (string line in File.ReadAllLines(FREEDOM_WALL_FILE))
                {
                    string[] parts = line.Split('|');
                    if (parts.Length >= 6)
                    {
                        bool isLocked = parts.Length >= 7 && parts[6].Equals("LOCKED", StringComparison.OrdinalIgnoreCase);
                        freedomWallPosts.Add(new FreedomWallPost(parts[0], parts[1], parts[2], parts[3], parts[4], parts[5], isLocked));
                    }
                }
            }

            bool isFirstRun = (!File.Exists(USERS_FILE) && !File.Exists(MOOD_FILE)) || systemUsers.Count == 0;
            if (isFirstRun)
            {
                EnforceImmutableThreeYearArchive(wipeUserAddedData: false);
            }
            else
            {
                LockAllFiles();
            }
        }

        private static List<User> GetCanonicalTwentyAccounts()
        {
            return new List<User>
            {
                // Admins (2)
                new AdminUser("progdev", "admin123", true, true),
                new AdminUser("admin_ken", "admin123", true, true),

                // Professionals (4: 2 Approved, 2 Pending)
                new ProfessionalUser("dr_clara", "psych123", true, true),
                new ProfessionalUser("dr_rafael", "psych123", true, true),
                new ProfessionalUser("dr_miguel", "psych123", false, true),
                new ProfessionalUser("dr_sofia", "psych123", false, true),

                // Guests (14)
                new GuestUser("guest", "123", true, true),
                new GuestUser("andrea", "123", true, true),
                new GuestUser("marco", "123", true, true),
                new GuestUser("bianca", "123", true, true),
                new GuestUser("carlo", "123", true, true),
                new GuestUser("danica", "123", true, true),
                new GuestUser("ethan", "123", true, true),
                new GuestUser("fatima", "123", true, true),
                new GuestUser("gabriel", "123", true, true),
                new GuestUser("hannah", "123", true, true),
                new GuestUser("ivan", "123", true, true),
                new GuestUser("jasmine", "123", true, true),
                new GuestUser("kyle", "123", true, true),
                new GuestUser("lara", "123", true, true)
            };
        }

        private static List<MoodRecord> GetCanonicalThreeYearMoods()
        {
            return new List<MoodRecord>
            {
                // --- YEAR 2024 (All 20 Accounts) ---
                new MoodRecord("progdev", "2024-01-15", "Hopeful", "Launched Hinga system and file locks.", true),
                new MoodRecord("admin_ken", "2024-01-28", "Calm", "Checked user accounts and system records.", true),
                new MoodRecord("dr_clara", "2024-02-05", "Grateful", "Joined Hinga to help support student wellness.", true),
                new MoodRecord("dr_rafael", "2024-02-11", "Hopeful", "Prepared calming tips for school stress.", true),
                new MoodRecord("dr_miguel", "2024-02-19", "Calm", "Sent details for account approval.", true),
                new MoodRecord("dr_sofia", "2024-02-25", "Hopeful", "Signed up to help students with stress.", true),
                new MoodRecord("guest", "2024-02-14", "Anxious", "Adjusting to new school workload and deadlines.", true),
                new MoodRecord("andrea", "2024-03-18", "Hopeful", "Started writing in my journal every morning.", true),
                new MoodRecord("marco", "2024-04-09", "Tired", "Late-night coding for programming lab.", true),
                new MoodRecord("bianca", "2024-05-12", "Calm", "Took a quiet Sunday afternoon to rest.", true),
                new MoodRecord("carlo", "2024-06-21", "Overwhelmed", "Back-to-back midterm exams this week.", true),
                new MoodRecord("danica", "2024-07-15", "Grateful", "Classmates helped explain hard calculus topics.", true),
                new MoodRecord("ethan", "2024-08-04", "Anxious", "Nervous about starting new engineering subjects.", true),
                new MoodRecord("fatima", "2024-08-27", "Happy", "Passed physics quiz with a high score.", true),
                new MoodRecord("gabriel", "2024-09-14", "Tired", "Commuting in heavy rain made the week tiring.", true),
                new MoodRecord("hannah", "2024-10-03", "Calm", "Practiced 4-4-4 breathing before class recitation.", true),
                new MoodRecord("ivan", "2024-10-22", "Hopeful", "Made a simple weekly study plan.", true),
                new MoodRecord("jasmine", "2024-11-11", "Grateful", "Supportive study group kept everyone going.", true),
                new MoodRecord("kyle", "2024-11-28", "Overwhelmed", "Too many project deadlines at once.", true),
                new MoodRecord("lara", "2024-12-16", "Happy", "Finished first semester finals and heading home.", true),

                // --- YEAR 2025 (All 20 Accounts) ---
                new MoodRecord("progdev", "2025-01-10", "Happy", "Upgraded UI and read-only file locks.", true),
                new MoodRecord("admin_ken", "2025-01-22", "Calm", "Reviewed user feedback and fixed UI issues.", true),
                new MoodRecord("dr_clara", "2025-02-04", "Happy", "Students are enjoying the guided breathing sessions.", true),
                new MoodRecord("dr_rafael", "2025-02-14", "Grateful", "Worked with teachers to help students manage exam stress.", true),
                new MoodRecord("dr_miguel", "2025-03-02", "Hopeful", "Updated profile while waiting for admin approval.", true),
                new MoodRecord("dr_sofia", "2025-03-19", "Calm", "Checked tips on the community wall.", true),
                new MoodRecord("guest", "2025-01-25", "Hopeful", "Set balanced study and rest schedules for the year.", true),
                new MoodRecord("andrea", "2025-02-19", "Happy", "Passed major defense and celebrated with friends.", true),
                new MoodRecord("marco", "2025-03-11", "Calm", "Taking short screen breaks every 90 minutes.", true),
                new MoodRecord("bianca", "2025-04-07", "Anxious", "Preparing for upcoming internship interviews.", true),
                new MoodRecord("carlo", "2025-05-14", "Grateful", "Got helpful advice from Dr. Clara.", true),
                new MoodRecord("danica", "2025-06-08", "Tired", "Long lab hours during summer classes.", true),
                new MoodRecord("ethan", "2025-07-20", "Calm", "Morning walks helped clear my head.", true),
                new MoodRecord("fatima", "2025-08-15", "Overwhelmed", "Balancing org duties and schoolwork.", true),
                new MoodRecord("gabriel", "2025-09-03", "Hopeful", "Feeling more confident with debugging and C#.", true),
                new MoodRecord("hannah", "2025-09-29", "Happy", "Won 2nd place in the campus hackathon.", true),
                new MoodRecord("ivan", "2025-10-17", "Anxious", "Worried about differential equations exam.", true),
                new MoodRecord("jasmine", "2025-11-05", "Calm", "Sticking to an 11 PM sleep schedule.", true),
                new MoodRecord("kyle", "2025-11-24", "Grateful", "Teamwork made our group project smoother.", true),
                new MoodRecord("lara", "2025-12-12", "Hopeful", "Excited for senior year opportunities.", true),

                // --- YEAR 2026 (All 20 Accounts) ---
                new MoodRecord("progdev", "2026-01-18", "Grateful", "Three full years of wellness records checked and saved.", true),
                new MoodRecord("admin_ken", "2026-02-02", "Happy", "All 20 accounts and files are running smoothly.", true),
                new MoodRecord("dr_clara", "2026-02-16", "Calm", "Checking 3-year student mood trends before finals.", true),
                new MoodRecord("dr_rafael", "2026-03-08", "Hopeful", "Students handle stress much better than in 2024.", true),
                new MoodRecord("dr_miguel", "2026-03-21", "Grateful", "Ready to help with final semester check-ins.", true),
                new MoodRecord("dr_sofia", "2026-04-05", "Hopeful", "Shared new rest tips for graduating students.", true),
                new MoodRecord("guest", "2026-02-10", "Grateful", "Supportive classmates and steady progress on projects.", true),
                new MoodRecord("andrea", "2026-03-04", "Calm", "Calming exercises really helped before exams.", true),
                new MoodRecord("marco", "2026-03-26", "Happy", "Code ran cleanly on the first try.", true),
                new MoodRecord("bianca", "2026-04-18", "Hopeful", "Finished internship requirements early.", true),
                new MoodRecord("carlo", "2026-05-09", "Calm", "Much better at pacing tasks compared to 2024.", true),
                new MoodRecord("danica", "2026-06-14", "Happy", "Celebrated finishing capstone documentation.", true),
                new MoodRecord("ethan", "2026-07-08", "Grateful", "Thankful for mentors who guided our research.", true),
                new MoodRecord("fatima", "2026-08-01", "Calm", "Keeping stress low through daily check-ins.", true),
                new MoodRecord("gabriel", "2026-08-23", "Tired", "Final polishing week, making sure to get enough rest.", true),
                new MoodRecord("hannah", "2026-09-12", "Hopeful", "Ready for final project presentation.", true),
                new MoodRecord("ivan", "2026-10-05", "Happy", "Passed mock defense with good feedback.", true),
                new MoodRecord("jasmine", "2026-10-21", "Grateful", "Consistent self-care habits paid off this year.", true),
                new MoodRecord("kyle", "2026-11-02", "Calm", "Focused and steady heading into finals.", true),
                new MoodRecord("lara", "2026-11-15", "Happy", "Proud of how far our whole batch has come.", true)
            };
        }

        private static List<JournalEntry> GetCanonicalThreeYearJournals()
        {
            return new List<JournalEntry>
            {
                new JournalEntry("guest", "2024-03-10", "Today I realized I put too much pressure on myself to finish everything at once. Taking things one step at a time.", true),
                new JournalEntry("andrea", "2024-09-15", "Writing my thoughts down makes heavy days feel much lighter.", true),
                new JournalEntry("marco", "2024-11-04", "Stepped away from the computer for 15 minutes when my code wouldn't work, and found the bug right after.", true),
                new JournalEntry("bianca", "2025-04-08", "Nervous about interviews next week, hoping to get advice from a counselor.", true),
                new JournalEntry("carlo", "2025-05-14", "Breaking big tasks into 30-minute chunks helped me stop procrastinating.", true),
                new JournalEntry("danica", "2025-07-22", "Reminding myself that resting is part of being productive.", true),
                new JournalEntry("ethan", "2025-09-10", "Looking back at my 2024 logs, I handle exam stress much more calmly now.", true),
                new JournalEntry("fatima", "2025-10-19", "Learned how to say no to extra tasks when my schedule is already full.", true),
                new JournalEntry("gabriel", "2026-02-14", "Started practicing the 5-4-3-2-1 grounding exercise whenever I feel overwhelmed.", true),
                new JournalEntry("hannah", "2026-04-27", "Writing what I am grateful for before bed has improved my sleep.", true),
                new JournalEntry("ivan", "2026-06-19", "Talked openly with my study group about burnout and we adjusted our schedule.", true),
                new JournalEntry("jasmine", "2026-08-30", "Proud of staying consistent with my wellness check-ins for three straight years.", true),
                new JournalEntry("kyle", "2026-10-11", "Deep breathing before presentations keeps my voice steady and mind clear.", true),
                new JournalEntry("lara", "2026-11-01", "Preparing for our final project defense. Breathing exercises keep me calm.", true)
            };
        }

        private static List<CopingTip> GetCanonicalTips()
        {
            return new List<CopingTip>
            {
                new CopingTip("dr_clara", "Try the 5-4-3-2-1 senses check whenever racing thoughts make it hard to focus.", true),
                new CopingTip("dr_rafael", "Take a 5-minute eye rest and deep breath after every 60 minutes of screen work.", true),
                new CopingTip("progdev", "Step away from your screen for 10 minutes after every 90 minutes of coding or studying.", true),
                new CopingTip("andrea", "Write down three small wins before sleeping, even on hard days.", true),
                new CopingTip("marco", "Drink a full glass of water before starting any tough study session.", true)
            };
        }

        private static List<ProfessionalAdvice> GetCanonicalAdvice()
        {
            return new List<ProfessionalAdvice>
            {
                new ProfessionalAdvice("dr_clara", "guest", "2025-05-16", "Great job knowing when to take a break during busy project weeks. Keep pairing short breaks with deep breathing.", true),
                new ProfessionalAdvice("dr_clara", "bianca", "2025-04-09", "Feeling nervous before interviews is normal. Focus on your checklist instead of trying to guess every question.", true),
                new ProfessionalAdvice("dr_rafael", "carlo", "2024-06-23", "During midterm weeks, aim for 7 hours of sleep instead of staying up all night—it helps your memory.", true),
                new ProfessionalAdvice("dr_rafael", "ivan", "2025-10-18", "Break hard math topics into 3 practice problems at a time so the work feels lighter.", true)
            };
        }

        private static List<UserFeedback> GetCanonicalFeedback()
        {
            return new List<UserFeedback>
            {
                new UserFeedback("guest", "2024-11-02", "Feature Request", "Can we filter our mood bar chart by year to compare progress?", "Resolved", true),
                new UserFeedback("andrea", "2025-09-10", "UI Praise", "The guided breathing timer is very calming and easy to follow.", "Resolved", true),
                new UserFeedback("marco", "2025-11-18", "UI / Design Suggestion", "Centered layout looks very clean when maximizing the console window.", "Resolved", true),
                new UserFeedback("guest", "2026-11-04", "Suggestion", "Please add an easy way to review past advice notes.", "Pending", true),
                new UserFeedback("dr_clara", "2026-11-10", "Professional Feature", "Adding a quick filter for recent chat notes would be helpful.", "Pending", true),
                new UserFeedback("bianca", "2026-11-14", "General Feedback", "The 3-year mood comparison makes personal growth easy to see.", "Pending", true)
            };
        }

        private static List<PrivateMessage> GetCanonicalPrivateMessages()
        {
            return new List<PrivateMessage>
            {
                new PrivateMessage("guest", "Guest", "dr_clara", "2025-05-15 14:20", "Hello Dr. Clara, I've been feeling overwhelmed with finals lately. Any tips on pacing?", true),
                new PrivateMessage("dr_clara", "Professional", "guest", "2025-05-15 16:05", "Hi! Try studying for 25 minutes, then taking a 5-minute stretch break.", true),
                new PrivateMessage("guest", "Guest", "dr_clara", "2025-05-16 09:10", "Thank you! That helped me finish two chapters without burning out.", true),
                new PrivateMessage("bianca", "Guest", "dr_rafael", "2025-04-08 10:30", "Good morning Dr. Rafael, I have an internship interview tomorrow and my heart won't stop racing.", true),
                new PrivateMessage("dr_rafael", "Professional", "bianca", "2025-04-08 11:15", "Good morning Bianca. Do two rounds of 4-4-4 breathing before going in, and remember an interview is just a conversation.", true)
            };
        }

        private static List<FreedomWallPost> GetCanonicalFreedomWallPosts()
        {
            return new List<FreedomWallPost>
            {
                new FreedomWallPost("FW-001", "ROOT", "guest", "Guest", "2025-10-12", "Sometimes engineering subjects feel impossible, but taking one breath at a time keeps me going.", true),
                new FreedomWallPost("FW-002", "FW-001", "dr_clara", "Professional", "2025-10-12", "You're doing great by pacing yourself. Progress in tough courses happens one small step at a time.", true),
                new FreedomWallPost("FW-003", "FW-001", "progdev", "Admin (ProgDev)", "2025-10-13", "Rooting for everyone pulling through this semester! Hinga is always here when you need a break.", true),
                new FreedomWallPost("FW-004", "ROOT", "Anonymous", "Guest", "2026-03-19", "Grateful to everyone who shares calming tips here. Reading them before exams really helps my nerves.", true),
                new FreedomWallPost("FW-005", "FW-004", "dr_rafael", "Professional", "2026-03-20", "Supporting each other is one of the best ways to beat school stress. Keep lifting one another up!", true)
            };
        }

        private static void EnforceImmutableThreeYearArchive(bool wipeUserAddedData = false)
        {
            var canonicalUsers = GetCanonicalTwentyAccounts();
            var canonicalMoods = GetCanonicalThreeYearMoods();
            var canonicalJournals = GetCanonicalThreeYearJournals();
            var canonicalTips = GetCanonicalTips();
            var canonicalAdvice = GetCanonicalAdvice();
            var canonicalFeedback = GetCanonicalFeedback();
            var canonicalPrivateMsgs = GetCanonicalPrivateMessages();
            var canonicalFreedomWall = GetCanonicalFreedomWallPosts();

            var extraUsers = wipeUserAddedData
                ? new List<User>()
                : systemUsers.Where(u => !canonicalUsers.Any(c => c.Username.Equals(u.Username, StringComparison.OrdinalIgnoreCase))).ToList();

            var extraMoods = wipeUserAddedData
                ? new List<MoodRecord>()
                : moodHistory.Where(m => !m.IsLockedArchive && !canonicalMoods.Any(c =>
                    c.Username.Equals(m.Username, StringComparison.OrdinalIgnoreCase) &&
                    c.DateLogged == m.DateLogged &&
                    c.Emotion == m.Emotion)).ToList();

            var extraJournals = wipeUserAddedData
                ? new List<JournalEntry>()
                : journalHistory.Where(j => !j.IsLockedArchive && !canonicalJournals.Any(c =>
                    c.Username.Equals(j.Username, StringComparison.OrdinalIgnoreCase) &&
                    c.DateLogged == j.DateLogged &&
                    c.Content == j.Content)).ToList();

            var extraTips = wipeUserAddedData
                ? new List<CopingTip>()
                : communityTips.Where(t => !t.IsLockedArchive && !canonicalTips.Any(c =>
                    c.Author.Equals(t.Author, StringComparison.OrdinalIgnoreCase) &&
                    c.Tip == t.Tip)).ToList();

            var extraAdvice = wipeUserAddedData
                ? new List<ProfessionalAdvice>()
                : clinicalAdviceList.Where(a => !a.IsLockedArchive && !canonicalAdvice.Any(c =>
                    c.ProfessionalName.Equals(a.ProfessionalName, StringComparison.OrdinalIgnoreCase) &&
                    c.TargetGuest.Equals(a.TargetGuest, StringComparison.OrdinalIgnoreCase) &&
                    c.DateGiven == a.DateGiven &&
                    c.AdviceText == a.AdviceText)).ToList();

            var extraFeedback = wipeUserAddedData
                ? new List<UserFeedback>()
                : feedbackList.Where(f => !f.IsLockedArchive && !canonicalFeedback.Any(c =>
                    c.Username.Equals(f.Username, StringComparison.OrdinalIgnoreCase) &&
                    c.DateSubmitted == f.DateSubmitted &&
                    c.Message == f.Message)).ToList();

            var extraPrivateMsgs = wipeUserAddedData
                ? new List<PrivateMessage>()
                : privateMessages.Where(pm => !pm.IsLockedArchive && !canonicalPrivateMsgs.Any(c =>
                    c.Sender.Equals(pm.Sender, StringComparison.OrdinalIgnoreCase) &&
                    c.Receiver.Equals(pm.Receiver, StringComparison.OrdinalIgnoreCase) &&
                    c.DateSent == pm.DateSent &&
                    c.Content == pm.Content)).ToList();

            var extraFreedomWall = wipeUserAddedData
                ? new List<FreedomWallPost>()
                : freedomWallPosts.Where(fw => !fw.IsLockedArchive && !canonicalFreedomWall.Any(c =>
                    c.PostId.Equals(fw.PostId, StringComparison.OrdinalIgnoreCase))).ToList();

            systemUsers.Clear();
            systemUsers.AddRange(canonicalUsers);
            systemUsers.AddRange(extraUsers);

            moodHistory.Clear();
            moodHistory.AddRange(canonicalMoods);
            moodHistory.AddRange(extraMoods);

            journalHistory.Clear();
            journalHistory.AddRange(canonicalJournals);
            journalHistory.AddRange(extraJournals);

            communityTips.Clear();
            communityTips.AddRange(canonicalTips);
            communityTips.AddRange(extraTips);

            clinicalAdviceList.Clear();
            clinicalAdviceList.AddRange(canonicalAdvice);
            clinicalAdviceList.AddRange(extraAdvice);

            feedbackList.Clear();
            feedbackList.AddRange(canonicalFeedback);
            feedbackList.AddRange(extraFeedback);

            privateMessages.Clear();
            privateMessages.AddRange(canonicalPrivateMsgs);
            privateMessages.AddRange(extraPrivateMsgs);

            freedomWallPosts.Clear();
            freedomWallPosts.AddRange(canonicalFreedomWall);
            freedomWallPosts.AddRange(extraFreedomWall);

            isThreeYearArchiveLocked = true;
            SaveArchiveLockState();
            SaveData();
        }

        private static void SetAllArchiveLocks(bool lockRecords)
        {
            isThreeYearArchiveLocked = lockRecords;
            SaveArchiveLockState();

            var canonicalUsernames = new HashSet<string>(
                GetCanonicalTwentyAccounts().Select(u => u.Username),
                StringComparer.OrdinalIgnoreCase);

            foreach (var u in systemUsers)
            {
                if (canonicalUsernames.Contains(u.Username))
                    u.IsProtected = lockRecords;
            }

            foreach (var m in moodHistory)
            {
                if (m.DateLogged.StartsWith("2024") || m.DateLogged.StartsWith("2025") || m.DateLogged.StartsWith("2026"))
                    m.IsLockedArchive = lockRecords;
            }

            foreach (var j in journalHistory)
            {
                if (j.DateLogged.StartsWith("2024") || j.DateLogged.StartsWith("2025") || j.DateLogged.StartsWith("2026"))
                    j.IsLockedArchive = lockRecords;
            }

            foreach (var t in communityTips) t.IsLockedArchive = lockRecords;
            foreach (var a in clinicalAdviceList) a.IsLockedArchive = lockRecords;
            foreach (var f in feedbackList) f.IsLockedArchive = lockRecords;
            foreach (var pm in privateMessages) pm.IsLockedArchive = lockRecords;
            foreach (var fw in freedomWallPosts) fw.IsLockedArchive = lockRecords;

            SaveData();
        }

        private static void EditLockedRecordsAsProgDev()
        {
            while (true)
            {
                DrawHeader("✏️ ProgDev • Edit Locked Records");
                string category = PromptChoice("📂 Pick a locked data category to edit:", new[]
                {
                    $"💭 Mood Records ({moodHistory.Count(m => m.IsLockedArchive)} locked)",
                    $"📖 Journal Entries ({journalHistory.Count(j => j.IsLockedArchive)} locked)",
                    $"🌻 Coping Tips ({communityTips.Count(t => t.IsLockedArchive)} locked)",
                    $"🩺 Clinical Advice ({clinicalAdviceList.Count(a => a.IsLockedArchive)} locked)",
                    $"📬 User Feedback ({feedbackList.Count(f => f.IsLockedArchive)} locked)",
                    $"💌 Private Messages ({privateMessages.Count(pm => pm.IsLockedArchive)} locked)",
                    $"🕊️ Freedom Wall Posts ({freedomWallPosts.Count(fw => fw.IsLockedArchive)} locked)",
                    "🔙 Back"
                });

                if (category.Contains("Back")) return;

                if (category.StartsWith("💭"))
                {
                    var locked = moodHistory.Where(m => m.IsLockedArchive).ToList();
                    if (locked.Count == 0) { WriteCenteredMarkup("[yellow]No locked mood records.[/]"); Pause(); continue; }

                    var choices = locked.Select((m, i) => $"#{i + 1} [{m.DateLogged}] {m.Username} - {m.Emotion}: {m.Note}").ToList();
                    choices.Add("🔙 Back");

                    string picked = PromptChoice("✏️ Select a locked mood record to edit:", choices);
                    if (picked.Contains("Back")) continue;

                    var target = locked[choices.IndexOf(picked)];
                    string newEmotion = PromptText($"💭 New mood (current: {target.Emotion}):");
                    if (!string.IsNullOrWhiteSpace(newEmotion)) target.Emotion = newEmotion.Trim();

                    string newNote = PromptText($"📝 New note (current: {target.Note}):");
                    if (!string.IsNullOrWhiteSpace(newNote)) target.Note = newNote.Trim();

                    SaveData();
                    WriteCenteredMarkup("[bold green]✅ Locked mood record updated.[/]");
                    Pause();
                }
                else if (category.StartsWith("📖"))
                {
                    var locked = journalHistory.Where(j => j.IsLockedArchive).ToList();
                    if (locked.Count == 0) { WriteCenteredMarkup("[yellow]No locked journal entries.[/]"); Pause(); continue; }

                    var choices = locked.Select((j, i) => $"#{i + 1} [{j.DateLogged}] {j.Username}: {j.Content}").ToList();
                    choices.Add("🔙 Back");

                    string picked = PromptChoice("✏️ Select a locked journal to edit:", choices);
                    if (picked.Contains("Back")) continue;

                    var target = locked[choices.IndexOf(picked)];
                    string newContent = PromptText("✍️ Enter updated journal content:");
                    if (string.IsNullOrWhiteSpace(newContent)) continue;

                    target.Content = newContent.Trim();
                    SaveData();
                    WriteCenteredMarkup("[bold green]✅ Locked journal entry updated.[/]");
                    Pause();
                }
                else if (category.StartsWith("🌻"))
                {
                    var locked = communityTips.Where(t => t.IsLockedArchive).ToList();
                    if (locked.Count == 0) { WriteCenteredMarkup("[yellow]No locked coping tips.[/]"); Pause(); continue; }

                    var choices = locked.Select((t, i) => $"#{i + 1} {t.Author}: {t.Tip}").ToList();
                    choices.Add("🔙 Back");

                    string picked = PromptChoice("✏️ Select a locked tip to edit:", choices);
                    if (picked.Contains("Back")) continue;

                    var target = locked[choices.IndexOf(picked)];
                    string newTip = PromptText("✍️ Enter updated coping tip:");
                    if (string.IsNullOrWhiteSpace(newTip)) continue;

                    target.Tip = newTip.Trim();
                    SaveData();
                    WriteCenteredMarkup("[bold green]✅ Locked coping tip updated.[/]");
                    Pause();
                }
                else if (category.StartsWith("🩺"))
                {
                    var locked = clinicalAdviceList.Where(a => a.IsLockedArchive).ToList();
                    if (locked.Count == 0) { WriteCenteredMarkup("[yellow]No locked clinical advice.[/]"); Pause(); continue; }

                    var choices = locked.Select((a, i) => $"#{i + 1} [{a.DateGiven}] {a.ProfessionalName} -> {a.TargetGuest}: {a.AdviceText}").ToList();
                    choices.Add("🔙 Back");

                    string picked = PromptChoice("✏️ Select a locked advice note to edit:", choices);
                    if (picked.Contains("Back")) continue;

                    var target = locked[choices.IndexOf(picked)];
                    string newAdvice = PromptText("✍️ Enter updated advice text:");
                    if (string.IsNullOrWhiteSpace(newAdvice)) continue;

                    target.AdviceText = newAdvice.Trim();
                    SaveData();
                    WriteCenteredMarkup("[bold green]✅ Locked clinical advice updated.[/]");
                    Pause();
                }
                else if (category.StartsWith("📬"))
                {
                    var locked = feedbackList.Where(f => f.IsLockedArchive).ToList();
                    if (locked.Count == 0) { WriteCenteredMarkup("[yellow]No locked feedback entries.[/]"); Pause(); continue; }

                    var choices = locked.Select((f, i) => $"#{i + 1} [{f.DateSubmitted}] {f.Username} [{f.Status}]: {f.Message}").ToList();
                    choices.Add("🔙 Back");

                    string picked = PromptChoice("✏️ Select a locked feedback item to edit:", choices);
                    if (picked.Contains("Back")) continue;

                    var target = locked[choices.IndexOf(picked)];
                    string newMsg = PromptText($"💬 New message (current: {target.Message}):");
                    if (!string.IsNullOrWhiteSpace(newMsg)) target.Message = newMsg.Trim();

                    string statusChoice = PromptChoice("📌 Set status:", new[] { "Pending", "Resolved", "Keep Current" });
                    if (statusChoice == "Pending" || statusChoice == "Resolved") target.Status = statusChoice;

                    SaveData();
                    WriteCenteredMarkup("[bold green]✅ Locked feedback updated.[/]");
                    Pause();
                }
                else if (category.StartsWith("💌"))
                {
                    var locked = privateMessages.Where(pm => pm.IsLockedArchive).ToList();
                    if (locked.Count == 0) { WriteCenteredMarkup("[yellow]No locked private messages.[/]"); Pause(); continue; }

                    var choices = locked.Select((pm, i) => $"#{i + 1} [{pm.DateSent}] {pm.Sender} -> {pm.Receiver}: {pm.Content}").ToList();
                    choices.Add("🔙 Back");

                    string picked = PromptChoice("✏️ Select a locked message to edit:", choices);
                    if (picked.Contains("Back")) continue;

                    var target = locked[choices.IndexOf(picked)];
                    string newContent = PromptText("✍️ Enter updated message content:");
                    if (string.IsNullOrWhiteSpace(newContent)) continue;

                    target.Content = newContent.Trim();
                    SaveData();
                    WriteCenteredMarkup("[bold green]✅ Locked message updated.[/]");
                    Pause();
                }
                else if (category.StartsWith("🕊️"))
                {
                    var locked = freedomWallPosts.Where(fw => fw.IsLockedArchive).ToList();
                    if (locked.Count == 0) { WriteCenteredMarkup("[yellow]No locked Freedom Wall posts.[/]"); Pause(); continue; }

                    var choices = locked.Select((fw, i) => $"#{i + 1} [{fw.PostId}] {fw.Author}: {fw.Content}").ToList();
                    choices.Add("🔙 Back");

                    string picked = PromptChoice("✏️ Select a locked post/reply to edit:", choices);
                    if (picked.Contains("Back")) continue;

                    var target = locked[choices.IndexOf(picked)];
                    string newContent = PromptText("✍️ Enter updated post content:");
                    if (string.IsNullOrWhiteSpace(newContent)) continue;

                    target.Content = newContent.Trim();
                    SaveData();
                    WriteCenteredMarkup("[bold green]✅ Locked Freedom Wall post updated.[/]");
                    Pause();
                }
            }
        }

        private static void DeleteLockedRecordsAsProgDev()
        {
            while (true)
            {
                DrawHeader("🗑️ ProgDev • Delete Locked Records");
                string category = PromptChoice("📂 Pick a locked data category to delete from:", new[]
                {
                    $"💭 Mood Records ({moodHistory.Count(m => m.IsLockedArchive)} locked)",
                    $"📖 Journal Entries ({journalHistory.Count(j => j.IsLockedArchive)} locked)",
                    $"🌻 Coping Tips ({communityTips.Count(t => t.IsLockedArchive)} locked)",
                    $"🩺 Clinical Advice ({clinicalAdviceList.Count(a => a.IsLockedArchive)} locked)",
                    $"📬 User Feedback ({feedbackList.Count(f => f.IsLockedArchive)} locked)",
                    $"💌 Private Messages ({privateMessages.Count(pm => pm.IsLockedArchive)} locked)",
                    $"🕊️ Freedom Wall Posts ({freedomWallPosts.Count(fw => fw.IsLockedArchive)} locked)",
                    "🔙 Back"
                });

                if (category.Contains("Back")) return;

                if (category.StartsWith("💭"))
                {
                    var locked = moodHistory.Where(m => m.IsLockedArchive).ToList();
                    if (locked.Count == 0) { WriteCenteredMarkup("[yellow]No locked mood records.[/]"); Pause(); continue; }

                    var labels = locked.Select((m, i) => $"#{i + 1} [{m.DateLogged}] {m.Username} - {m.Emotion}: {m.Note}").ToList();
                    var picked = PromptMultiChoice("🗑️ Select locked mood records to delete:", labels);
                    if (picked.Count == 0) continue;

                    string confirm = PromptChoice($"⚠️ Permanently delete {picked.Count} locked mood record(s)?", new[] { "🗑️ Yes, Delete", "❌ Cancel" });
                    if (!confirm.Contains("Yes, Delete")) continue;

                    foreach (int idx in picked) moodHistory.Remove(locked[idx]);
                    SaveData();
                    WriteCenteredMarkup($"[bold red]🗑️ Deleted {picked.Count} locked mood record(s).[/]");
                    Pause();
                }
                else if (category.StartsWith("📖"))
                {
                    var locked = journalHistory.Where(j => j.IsLockedArchive).ToList();
                    if (locked.Count == 0) { WriteCenteredMarkup("[yellow]No locked journal entries.[/]"); Pause(); continue; }

                    var labels = locked.Select((j, i) => $"#{i + 1} [{j.DateLogged}] {j.Username}: {j.Content}").ToList();
                    var picked = PromptMultiChoice("🗑️ Select locked journals to delete:", labels);
                    if (picked.Count == 0) continue;

                    string confirm = PromptChoice($"⚠️ Permanently delete {picked.Count} locked journal(s)?", new[] { "🗑️ Yes, Delete", "❌ Cancel" });
                    if (!confirm.Contains("Yes, Delete")) continue;

                    foreach (int idx in picked) journalHistory.Remove(locked[idx]);
                    SaveData();
                    WriteCenteredMarkup($"[bold red]🗑️ Deleted {picked.Count} locked journal(s).[/]");
                    Pause();
                }
                else if (category.StartsWith("🌻"))
                {
                    var locked = communityTips.Where(t => t.IsLockedArchive).ToList();
                    if (locked.Count == 0) { WriteCenteredMarkup("[yellow]No locked coping tips.[/]"); Pause(); continue; }

                    var labels = locked.Select((t, i) => $"#{i + 1} {t.Author}: {t.Tip}").ToList();
                    var picked = PromptMultiChoice("🗑️ Select locked tips to delete:", labels);
                    if (picked.Count == 0) continue;

                    string confirm = PromptChoice($"⚠️ Permanently delete {picked.Count} locked tip(s)?", new[] { "🗑️ Yes, Delete", "❌ Cancel" });
                    if (!confirm.Contains("Yes, Delete")) continue;

                    foreach (int idx in picked) communityTips.Remove(locked[idx]);
                    SaveData();
                    WriteCenteredMarkup($"[bold red]🗑️ Deleted {picked.Count} locked tip(s).[/]");
                    Pause();
                }
                else if (category.StartsWith("🩺"))
                {
                    var locked = clinicalAdviceList.Where(a => a.IsLockedArchive).ToList();
                    if (locked.Count == 0) { WriteCenteredMarkup("[yellow]No locked advice notes.[/]"); Pause(); continue; }

                    var labels = locked.Select((a, i) => $"#{i + 1} [{a.DateGiven}] {a.ProfessionalName} -> {a.TargetGuest}: {a.AdviceText}").ToList();
                    var picked = PromptMultiChoice("🗑️ Select locked advice notes to delete:", labels);
                    if (picked.Count == 0) continue;

                    string confirm = PromptChoice($"⚠️ Permanently delete {picked.Count} locked advice note(s)?", new[] { "🗑️ Yes, Delete", "❌ Cancel" });
                    if (!confirm.Contains("Yes, Delete")) continue;

                    foreach (int idx in picked) clinicalAdviceList.Remove(locked[idx]);
                    SaveData();
                    WriteCenteredMarkup($"[bold red]🗑️ Deleted {picked.Count} locked advice note(s).[/]");
                    Pause();
                }
                else if (category.StartsWith("📬"))
                {
                    var locked = feedbackList.Where(f => f.IsLockedArchive).ToList();
                    if (locked.Count == 0) { WriteCenteredMarkup("[yellow]No locked feedback entries.[/]"); Pause(); continue; }

                    var labels = locked.Select((f, i) => $"#{i + 1} [{f.DateSubmitted}] {f.Username}: {f.Message}").ToList();
                    var picked = PromptMultiChoice("🗑️ Select locked feedback to delete:", labels);
                    if (picked.Count == 0) continue;

                    string confirm = PromptChoice($"⚠️ Permanently delete {picked.Count} locked feedback item(s)?", new[] { "🗑️ Yes, Delete", "❌ Cancel" });
                    if (!confirm.Contains("Yes, Delete")) continue;

                    foreach (int idx in picked) feedbackList.Remove(locked[idx]);
                    SaveData();
                    WriteCenteredMarkup($"[bold red]🗑️ Deleted {picked.Count} locked feedback item(s).[/]");
                    Pause();
                }
                else if (category.StartsWith("💌"))
                {
                    var locked = privateMessages.Where(pm => pm.IsLockedArchive).ToList();
                    if (locked.Count == 0) { WriteCenteredMarkup("[yellow]No locked messages.[/]"); Pause(); continue; }

                    var labels = locked.Select((pm, i) => $"#{i + 1} [{pm.DateSent}] {pm.Sender} -> {pm.Receiver}: {pm.Content}").ToList();
                    var picked = PromptMultiChoice("🗑️ Select locked messages to delete:", labels);
                    if (picked.Count == 0) continue;

                    string confirm = PromptChoice($"⚠️ Permanently delete {picked.Count} locked message(s)?", new[] { "🗑️ Yes, Delete", "❌ Cancel" });
                    if (!confirm.Contains("Yes, Delete")) continue;

                    foreach (int idx in picked) privateMessages.Remove(locked[idx]);
                    SaveData();
                    WriteCenteredMarkup($"[bold red]🗑️ Deleted {picked.Count} locked message(s).[/]");
                    Pause();
                }
                else if (category.StartsWith("🕊️"))
                {
                    var locked = freedomWallPosts.Where(fw => fw.IsLockedArchive).ToList();
                    if (locked.Count == 0) { WriteCenteredMarkup("[yellow]No locked Freedom Wall posts.[/]"); Pause(); continue; }

                    var labels = locked.Select((fw, i) => $"#{i + 1} [{fw.PostId}] {fw.Author}: {fw.Content}").ToList();
                    var picked = PromptMultiChoice("🗑️ Select locked posts to delete:", labels);
                    if (picked.Count == 0) continue;

                    string confirm = PromptChoice($"⚠️ Permanently delete {picked.Count} locked post(s)?", new[] { "🗑️ Yes, Delete", "❌ Cancel" });
                    if (!confirm.Contains("Yes, Delete")) continue;

                    foreach (int idx in picked)
                    {
                        var post = locked[idx];
                        freedomWallPosts.Remove(post);
                        if (post.ParentId == "ROOT")
                        {
                            freedomWallPosts.RemoveAll(r => r.ParentId == post.PostId);
                        }
                    }
                    SaveData();
                    WriteCenteredMarkup($"[bold red]🗑️ Deleted {picked.Count} locked post(s).[/]");
                    Pause();
                }
            }
        }

        private static void ManageThreeYearArchiveControl()
        {
            while (true)
            {
                string stateBadge = isThreeYearArchiveLocked
                    ? "[bold green]🔒 LOCKED[/]"
                    : "[bold yellow]🔓 UNLOCKED[/]";

                DrawHeader("🛡️ 3-Year Archive Control", () =>
                {
                    var panel = new Panel(
                        $"[bold white]Archive State:[/] {stateBadge}\n" +
                        $"[bold white]Active Operator:[/] [cyan]{Markup.Escape(CurrentSessionUser.Username)}[/]\n\n" +
                        "[grey]• ProgDev has full authority to unlock the archive, edit/delete locked records directly, or restore defaults.[/]")
                        .Header("[bold cyan]🗄️ Archive Security[/]")
                        .Border(BoxBorder.Rounded)
                        .BorderColor(isThreeYearArchiveLocked ? Color.Green : Color.Yellow)
                        .Padding(2, 1);

                    AnsiConsole.Write(Align.Center(panel));
                    AnsiConsole.WriteLine();
                });

                var options = new List<string>
                {
                    "🔒 Lock All 3-Year Records"
                };

                if (IsProgDev())
                {
                    options.Add("🔓 Unlock All 3-Year Archive Data (ProgDev)");
                    options.Add("✏️ Edit Locked Records (ProgDev)");
                    options.Add("🗑️ Delete Specific Locked Records (ProgDev)");
                    options.Add("♻️ Restore Original 2024–2026 Starter Data (ProgDev)");
                }

                options.Add("🔙 Back to Dashboard");

                string choice = PromptChoice("🛠️ Choose an archive action:", options);

                if (choice.Contains("Back to Dashboard")) break;

                if (choice.StartsWith("🔒 Lock"))
                {
                    SetAllArchiveLocks(lockRecords: true);
                    WriteCenteredMarkup("[bold green]🔒 All 3-year records and starter accounts are now LOCKED.[/]");
                    Pause();
                }
                else if (choice.StartsWith("🔓 Unlock"))
                {
                    string confirmPass = PromptText("🔑 Enter 'progdev' password to confirm unlock:", isSecret: true);
                    if (string.IsNullOrWhiteSpace(confirmPass)) continue;

                    if (confirmPass != CurrentSessionUser.Password)
                    {
                        WriteCenteredMarkup("[bold red]❌ Incorrect password. Archive remains locked.[/]");
                        Pause();
                        continue;
                    }

                    string confirm = PromptChoice("⚠️ Unlock all 2024–2026 starter accounts and records?", new[]
                    {
                        "🔓 Yes, Unlock Everything",
                        "🛡️ Cancel"
                    });

                    if (confirm.Contains("Yes, Unlock"))
                    {
                        SetAllArchiveLocks(lockRecords: false);
                        WriteCenteredMarkup("[bold yellow]🔓 Archive unlocked! All records and accounts are now editable.[/]");
                        Pause();
                    }
                }
                else if (choice.StartsWith("✏️ Edit"))
                {
                    EditLockedRecordsAsProgDev();
                }
                else if (choice.StartsWith("🗑️ Delete Specific"))
                {
                    DeleteLockedRecordsAsProgDev();
                }
                else if (choice.StartsWith("♻️ Restore Original"))
                {
                    string confirm = PromptChoice("⚠️ Re-seed any deleted 2024–2026 starter accounts and records?", new[]
                    {
                        "♻️ Yes, Restore Original Archive",
                        "❌ Cancel"
                    });

                    if (confirm.Contains("Yes, Restore"))
                    {
                        EnforceImmutableThreeYearArchive(wipeUserAddedData: false);
                        WriteCenteredMarkup("[bold green]🛡️ Original 2024–2026 archive restored and locked![/]");
                        Pause();
                    }
                }
            }
        }

        private static void SyncConsoleSize()
        {
            try
            {
                if (Console.WindowWidth > 10)
                    AnsiConsole.Profile.Width = Console.WindowWidth;
                if (Console.WindowHeight > 5)
                    AnsiConsole.Profile.Height = Console.WindowHeight;
            }
            catch { }
        }

        private static void WriteCenteredMarkup(string markup)
        {
            SyncConsoleSize();
            AnsiConsole.Write(Align.Center(new Markup(markup + "\n")));
        }

        private static int GetCenterOffset(int blockWidth)
        {
            try
            {
                int width = Console.WindowWidth > 10 ? Console.WindowWidth : 80;
                return Math.Max(0, (width - blockWidth) / 2);
            }
            catch
            {
                return 0;
            }
        }

        private static void DrawHeader(string title, Action extraBody = null)
        {
            lastHeaderTitle = title;
            lastHeaderBody = extraBody;
            SyncConsoleSize();

            AnsiConsole.Clear();
            AnsiConsole.WriteLine();
            string roleBadge = CurrentSessionUser != null
                ? $"[bold yellow]✨ {Markup.Escape(CurrentSessionUser.Username)}[/] ([cyan]{Markup.Escape(CurrentSessionUser.Role)}[/])"
                : "[grey]🌙 Not Logged In[/]";

            string archiveBadge = isThreeYearArchiveLocked
                ? "[dim]🛡️ 3-Year Records Protected[/]"
                : "[bold yellow]🔓 3-Year Records Unlocked[/]";

            var rule = new Rule($"[bold green]🌿 HINGA[/] [white]|[/] [bold cyan]{Markup.Escape(title.ToUpper())} ✨[/]")
            {
                Justification = Justify.Center,
                Style = Style.Parse("cyan")
            };
            AnsiConsole.Write(rule);
            WriteCenteredMarkup($"[grey]Logged in as:[/] {roleBadge}   [grey]|[/]   {archiveBadge}");
            AnsiConsole.WriteLine();

            extraBody?.Invoke();
        }

        private static string GetDailyGroundingQuote()
        {
            string[] quotes =
            {
                "🌸 \"You don't have to finish the whole semester in one afternoon.\"",
                "🌱 \"Small progress is still progress, even one breath at a time.\"",
                "☁️ \"Rest is not a reward—it is what keeps you going.\"",
                "🍃 \"Name five things you see, four you feel, and three you hear.\"",
                "🌤️ \"A hard day is just passing weather, not forever.\""
            };
            int index = DateTime.Now.DayOfYear % quotes.Length;
            return quotes[index];
        }

        private static void RenderWellnessHUD()
        {
            if (CurrentSessionUser == null) return;

            var hudGrid = new Grid();
            hudGrid.AddColumn(new GridColumn().NoWrap().PadRight(3));
            hudGrid.AddColumn(new GridColumn());

            if (CurrentSessionUser is GuestUser)
            {
                var myMoods = moodHistory
                    .Where(m => m.Username.Equals(CurrentSessionUser.Username, StringComparison.OrdinalIgnoreCase))
                    .OrderByDescending(m => m.DateLogged)
                    .ToList();

                string latestMood = myMoods.Count > 0
                    ? $"[cyan]{Markup.Escape(myMoods[0].Emotion)}[/] [dim]({Markup.Escape(myMoods[0].DateLogged)})[/]"
                    : "[grey]None yet[/]";

                int journalCount = journalHistory.Count(j => j.Username.Equals(CurrentSessionUser.Username, StringComparison.OrdinalIgnoreCase));
                int chatCount = privateMessages.Count(m => m.Receiver.Equals(CurrentSessionUser.Username, StringComparison.OrdinalIgnoreCase));
                int wallCount = freedomWallPosts.Count(p => p.ParentId == "ROOT");

                string statsMarkup =
                    $"[bold yellow]💭 Latest Mood:[/] {latestMood}\n" +
                    $"[bold yellow]📊 Check-Ins:[/] [green]{myMoods.Count}[/]   [bold yellow]📖 Journals:[/] [cyan]{journalCount}[/]\n" +
                    $"[bold yellow]💌 Messages:[/] [green]{chatCount}[/]   [bold yellow]🕊️ Freedom Wall:[/] [cyan]{wallCount}[/]";

                var leftBox = new Panel(statsMarkup)
                    .Header("[bold green]🌱 Your Summary[/]")
                    .Border(BoxBorder.Rounded)
                    .BorderColor(Color.Green)
                    .Padding(1, 0);

                var rightBox = new Panel($"[italic white]{Markup.Escape(GetDailyGroundingQuote())}[/]\n[dim]— 🌿 Hinga Daily Note[/]")
                    .Header("[bold cyan]✨ Daily Reminder[/]")
                    .Border(BoxBorder.Rounded)
                    .BorderColor(Color.Cyan1)
                    .Padding(1, 0);

                hudGrid.AddRow(leftBox, rightBox);
            }
            else if (CurrentSessionUser is ProfessionalUser)
            {
                int totalGuests = systemUsers.Count(u => u is GuestUser);
                int totalJournals = journalHistory.Count;
                int myChats = privateMessages.Count(m =>
                    m.Sender.Equals(CurrentSessionUser.Username, StringComparison.OrdinalIgnoreCase) ||
                    m.Receiver.Equals(CurrentSessionUser.Username, StringComparison.OrdinalIgnoreCase));
                int anxiousOrOverwhelmed = moodHistory.Count(m =>
                    m.Emotion.Contains("Anxious", StringComparison.OrdinalIgnoreCase) ||
                    m.Emotion.Contains("Overwhelmed", StringComparison.OrdinalIgnoreCase));

                string clinicalStats =
                    $"[bold yellow]👥 Total Guests:[/] [cyan]{totalGuests}[/]   [bold yellow]📖 Guest Journals:[/] [green]{totalJournals}[/]\n" +
                    $"[bold yellow]🌧️ High-Stress Logs (2024–2026):[/] [red]{anxiousOrOverwhelmed}[/]\n" +
                    $"[bold yellow]💌 Your Chat Messages:[/] [green]{myChats}[/]";

                var leftBox = new Panel(clinicalStats)
                    .Header("[bold green]🩺 Guest Overview[/]")
                    .Border(BoxBorder.Rounded)
                    .BorderColor(Color.Green)
                    .Padding(1, 0);

                var rightBox = new Panel("[white]💡 Tip: Check [cyan]💌 Private Chat[/] or reply to students on the [green]🕊️ Freedom Wall[/] to share support.[/]")
                    .Header("[bold yellow]✨ Quick Tip[/]")
                    .Border(BoxBorder.Rounded)
                    .BorderColor(Color.Yellow)
                    .Padding(1, 0);

                hudGrid.AddRow(leftBox, rightBox);
            }
            else if (CurrentSessionUser is AdminUser)
            {
                int pendingProfs = systemUsers.Count(u => u is ProfessionalUser && !u.IsApproved);
                int pendingFeedback = feedbackList.Count(f => f.Status == "Pending");
                int totalRecords = moodHistory.Count + journalHistory.Count + privateMessages.Count + freedomWallPosts.Count;

                string adminStats =
                    $"[bold yellow]👤 Total Users:[/] [cyan]{systemUsers.Count}[/]   [bold yellow]⏳ Pending Pros:[/] [{(pendingProfs > 0 ? "yellow" : "green")}]{pendingProfs}[/]\n" +
                    $"[bold yellow]📬 Unread Feedback:[/] [{(pendingFeedback > 0 ? "yellow" : "green")}]{pendingFeedback}[/]\n" +
                    $"[bold yellow]📦 Saved Records:[/] [green]{totalRecords}[/]";

                var leftBox = new Panel(adminStats)
                    .Header("[bold yellow]🛠️ System Overview[/]")
                    .Border(BoxBorder.Rounded)
                    .BorderColor(Color.Yellow)
                    .Padding(1, 0);

                string safetyText = isThreeYearArchiveLocked
                    ? "[white]🛡️ All [cyan]8 data files[/] are Read-Only and 3-year archive records are [green]LOCKED[/].[/]"
                    : "[white]🔓 3-Year archive records are currently [yellow]UNLOCKED[/] for editing & deletion.[/]";

                var rightBox = new Panel(safetyText)
                    .Header(isThreeYearArchiveLocked ? "[bold green]🔒 File Safety[/]" : "[bold yellow]🔓 Archive Status[/]")
                    .Border(BoxBorder.Rounded)
                    .BorderColor(isThreeYearArchiveLocked ? Color.Green : Color.Yellow)
                    .Padding(1, 0);

                hudGrid.AddRow(leftBox, rightBox);
            }

            AnsiConsole.Write(Align.Center(hudGrid));
            AnsiConsole.WriteLine();
        }

        private static ConsoleKey ReadKeyWithResize(Action onResize)
        {
            int trackedWidth = 80;
            int trackedHeight = 25;
            try
            {
                trackedWidth = Console.WindowWidth;
                trackedHeight = Console.WindowHeight;
            }
            catch { }

            while (true)
            {
                if (Console.KeyAvailable)
                {
                    return Console.ReadKey(true).Key;
                }

                try
                {
                    if (Console.WindowWidth != trackedWidth || Console.WindowHeight != trackedHeight)
                    {
                        Thread.Sleep(60);
                        trackedWidth = Console.WindowWidth;
                        trackedHeight = Console.WindowHeight;
                        SyncConsoleSize();
                        onResize?.Invoke();
                    }
                }
                catch { }

                Thread.Sleep(35);
            }
        }

        private static void Pause()
        {
            void RenderFooter()
            {
                AnsiConsole.WriteLine();
                WriteCenteredMarkup("[dim]✨ Press any key to continue...[/]");
            }

            RenderFooter();
            ReadKeyWithResize(() =>
            {
                DrawHeader(lastHeaderTitle, lastHeaderBody);
                RenderFooter();
            });
        }

        private static string PromptText(string label, bool isSecret = false)
        {
            SyncConsoleSize();
            try { Console.CursorVisible = true; } catch { }
            WriteCenteredMarkup("[dim](Leave blank and press Enter to go back ↩️)[/]");
            int pad = GetCenterOffset(Math.Max(36, label.Length + 15));
            try { Console.SetCursorPosition(pad, Console.CursorTop); } catch { }

            var prompt = new TextPrompt<string>($"[green]{Markup.Escape(label)}[/]")
                .AllowEmpty();
            if (isSecret) prompt.Secret('*');
            string result = AnsiConsole.Prompt(prompt);
            try { Console.CursorVisible = false; } catch { }
            return result;
        }

        private static string PromptDate()
        {
            string today = DateTime.Now.ToString("yyyy-MM-dd");
            string dateChoice = PromptChoice("📅 Pick a date:", new[]
            {
                $"✨ Today ({today})",
                "🗓️ Type Custom Date",
                "🔙 Back"
            });

            if (dateChoice.Contains("Back")) return null;
            if (dateChoice.Contains("Today")) return today;

            string customDate = PromptText("🗓️ Enter date (YYYY-MM-DD):");
            if (string.IsNullOrWhiteSpace(customDate)) return null;
            return customDate;
        }

        private static string PromptChoice(string title, IEnumerable<string> choices)
        {
            var choiceList = choices.ToList();
            if (choiceList.Count == 0) return string.Empty;

            try { Console.CursorVisible = false; } catch { }

            int selectedIndex = 0;
            int blockWidth = Math.Max(title.Length, choiceList.Max(c => c.Length)) + 6;
            bool firstRender = true;

            void RenderTitle()
            {
                WriteCenteredMarkup($"[bold cyan]{Markup.Escape(title)}[/]");
                AnsiConsole.WriteLine();
            }

            RenderTitle();

            while (true)
            {
                SyncConsoleSize();
                int leftOffset = GetCenterOffset(blockWidth);
                string leftPad = new string(' ', leftOffset);

                if (!firstRender)
                {
                    try
                    {
                        int top = Math.Max(0, Console.CursorTop - choiceList.Count);
                        Console.SetCursorPosition(0, top);
                    }
                    catch { }
                }

                for (int i = 0; i < choiceList.Count; i++)
                {
                    string escaped = Markup.Escape(choiceList[i]);
                    if (i == selectedIndex)
                    {
                        AnsiConsole.MarkupLine($"{leftPad}[bold cyan]❯ {escaped}[/]");
                    }
                    else
                    {
                        AnsiConsole.MarkupLine($"{leftPad}[white]  {escaped}[/]");
                    }
                }

                firstRender = false;
                ConsoleKey key = ReadKeyWithResize(() =>
                {
                    DrawHeader(lastHeaderTitle, lastHeaderBody);
                    RenderTitle();
                    firstRender = true;
                });

                if (key == ConsoleKey.UpArrow)
                {
                    selectedIndex = (selectedIndex - 1 + choiceList.Count) % choiceList.Count;
                }
                else if (key == ConsoleKey.DownArrow)
                {
                    selectedIndex = (selectedIndex + 1) % choiceList.Count;
                }
                else if (key == ConsoleKey.Enter)
                {
                    return choiceList[selectedIndex];
                }
            }
        }

        private static List<int> PromptMultiChoice(string title, IList<string> items)
        {
            var selectedIndices = new HashSet<int>();
            if (items.Count == 0) return new List<int>();

            try { Console.CursorVisible = false; } catch { }

            int cursorIndex = 0;
            int blockWidth = Math.Max(45, items.Max(c => c.Length)) + 8;
            bool firstRender = true;

            void RenderTitle()
            {
                WriteCenteredMarkup($"[bold cyan]{Markup.Escape(title)}[/]");
                WriteCenteredMarkup("[dim](⬆️/⬇️: Move • Space: Select • Enter: Confirm • Esc: Cancel)[/]");
                AnsiConsole.WriteLine();
            }

            RenderTitle();

            while (true)
            {
                SyncConsoleSize();
                int leftOffset = GetCenterOffset(blockWidth);
                string leftPad = new string(' ', leftOffset);

                if (!firstRender)
                {
                    try
                    {
                        int top = Math.Max(0, Console.CursorTop - items.Count);
                        Console.SetCursorPosition(0, top);
                    }
                    catch { }
                }

                for (int i = 0; i < items.Count; i++)
                {
                    bool isChecked = selectedIndices.Contains(i);
                    string checkbox = isChecked ? "[[✅]]" : "[[  ]]";
                    string escaped = Markup.Escape(items[i]);

                    if (i == cursorIndex)
                    {
                        AnsiConsole.MarkupLine($"{leftPad}[bold cyan]❯ {checkbox} {escaped}[/]");
                    }
                    else if (isChecked)
                    {
                        AnsiConsole.MarkupLine($"{leftPad}[green]  {checkbox} {escaped}[/]");
                    }
                    else
                    {
                        AnsiConsole.MarkupLine($"{leftPad}[white]  {checkbox} {escaped}[/]");
                    }
                }

                firstRender = false;
                ConsoleKey key = ReadKeyWithResize(() =>
                {
                    DrawHeader(lastHeaderTitle, lastHeaderBody);
                    RenderTitle();
                    firstRender = true;
                });

                if (key == ConsoleKey.UpArrow)
                {
                    cursorIndex = (cursorIndex - 1 + items.Count) % items.Count;
                }
                else if (key == ConsoleKey.DownArrow)
                {
                    cursorIndex = (cursorIndex + 1) % items.Count;
                }
                else if (key == ConsoleKey.Spacebar)
                {
                    if (selectedIndices.Contains(cursorIndex)) selectedIndices.Remove(cursorIndex);
                    else selectedIndices.Add(cursorIndex);
                }
                else if (key == ConsoleKey.Escape)
                {
                    return new List<int>();
                }
                else if (key == ConsoleKey.Enter)
                {
                    return selectedIndices.OrderBy(x => x).ToList();
                }
            }
        }

        private static void ShowWelcomeScreen()
        {
            void RenderWelcome()
            {
                SyncConsoleSize();
                AnsiConsole.Clear();

                int verticalPad = 2;
                try { verticalPad = Math.Max(2, (Console.WindowHeight - 17) / 2); } catch { }
                for (int i = 0; i < verticalPad; i++) AnsiConsole.WriteLine();

                AnsiConsole.Write(
                    new FigletText("HINGA")
                        .Centered()
                        .Color(Color.Green)
                );

                var welcomePanel = new Panel(
                    "[bold white]🌿 Your Safe Space to Breathe, Reflect & Connect ✨[/]\n" +
                    "[grey]💭 Track moods • 📖 Write journals • 💌 Chat with professionals • 🕊️ Share on the Freedom Wall[/]")
                    .Border(BoxBorder.Rounded)
                    .BorderColor(Color.Green)
                    .Padding(2, 1);

                AnsiConsole.Write(Align.Center(welcomePanel));
                AnsiConsole.WriteLine();
                WriteCenteredMarkup("[dim]🌸 Press any key to start...[/]");
            }

            RenderWelcome();
            ReadKeyWithResize(RenderWelcome);
        }

        private static void ShowPersonalWellnessInsights(string targetUsername)
        {
            var userMoods = moodHistory
                .Where(m => m.Username.Equals(targetUsername, StringComparison.OrdinalIgnoreCase))
                .OrderBy(m => m.DateLogged)
                .ToList();

            DrawHeader($"Mood Summary • {targetUsername}", () =>
            {
                if (userMoods.Count == 0)
                {
                    WriteCenteredMarkup("[yellow]🌱 No mood logs yet. Add a check-in to see your summary![/]");
                    return;
                }

                string[] uplifting = { "Calm", "Happy", "Hopeful", "Grateful" };
                int positiveCount = userMoods.Count(m => uplifting.Any(u => m.Emotion.Contains(u, StringComparison.OrdinalIgnoreCase)));
                int heavyCount = userMoods.Count - positiveCount;

                var topEmotion = userMoods
                    .GroupBy(m => m.Emotion)
                    .OrderByDescending(g => g.Count())
                    .First();

                var breakdown = new BreakdownChart()
                    .Width(60)
                    .AddItem("☀️ Calm / Positive", positiveCount, Color.Green)
                    .AddItem("🌧️ Heavy / Stressed", heavyCount, Color.Orange1);

                var insightPanel = new Panel(
                    $"[bold white]📊 Total Logs:[/] [cyan]{userMoods.Count}[/]   |   " +
                    $"[bold white]🌟 Most Common Mood:[/] [yellow]{Markup.Escape(topEmotion.Key)}[/] ({topEmotion.Count()}x)\n" +
                    $"[bold white]🗓️ First Entry:[/] [grey]{Markup.Escape(userMoods.First().DateLogged)}[/]   |   " +
                    $"[bold white]✨ Latest Entry:[/] [grey]{Markup.Escape(userMoods.Last().DateLogged)}[/]")
                    .Header("[bold cyan]💛 Your Mood Balance[/]")
                    .Border(BoxBorder.Rounded)
                    .BorderColor(Color.Cyan1)
                    .Padding(2, 1);

                AnsiConsole.Write(Align.Center(insightPanel));
                AnsiConsole.WriteLine();
                AnsiConsole.Write(Align.Center(breakdown));
                AnsiConsole.WriteLine();

                var byYear = userMoods
                    .GroupBy(m => m.DateLogged.Length >= 4 ? m.DateLogged.Substring(0, 4) : "Other")
                    .OrderBy(g => g.Key);

                var yearTable = new Table().Border(TableBorder.Rounded).BorderColor(Color.Grey);
                yearTable.AddColumn("[bold yellow]📅 Year[/]");
                yearTable.AddColumn("[bold yellow]🔢 Logs[/]");
                yearTable.AddColumn("[bold yellow]💭 Moods Felt[/]");

                foreach (var yg in byYear)
                {
                    string moodsList = string.Join(", ", yg.Select(x => x.Emotion).Distinct());
                    yearTable.AddRow(yg.Key, yg.Count().ToString(), $"[cyan]{Markup.Escape(moodsList)}[/]");
                }

                AnsiConsole.Write(Align.Center(yearTable));
            });
            Pause();
        }

        private static void RunPrivateConversationModule()
        {
            bool isGuest = CurrentSessionUser is GuestUser;
            bool isProf = CurrentSessionUser is ProfessionalUser;

            if (!isGuest && !isProf)
            {
                DrawHeader("Access Denied", () =>
                {
                    WriteCenteredMarkup("[bold red]🔒 Private chats are only for Guests and Approved Professionals.[/]");
                });
                Pause();
                return;
            }

            while (true)
            {
                DrawHeader("Private Chat");

                var partners = isGuest
                    ? systemUsers.Where(u => u is ProfessionalUser && u.IsApproved).ToList()
                    : systemUsers.Where(u => u is GuestUser).ToList();

                if (partners.Count == 0)
                {
                    WriteCenteredMarkup("[yellow]🌱 No one is available to chat right now.[/]");
                    Pause();
                    return;
                }

                var partnerOptions = new List<string>();
                foreach (var p in partners)
                {
                    int msgCount = privateMessages.Count(m =>
                        (m.Sender.Equals(CurrentSessionUser.Username, StringComparison.OrdinalIgnoreCase) && m.Receiver.Equals(p.Username, StringComparison.OrdinalIgnoreCase)) ||
                        (m.Sender.Equals(p.Username, StringComparison.OrdinalIgnoreCase) && m.Receiver.Equals(CurrentSessionUser.Username, StringComparison.OrdinalIgnoreCase)));

                    string roleIcon = p is ProfessionalUser ? "🩺" : "🌱";
                    string countTag = msgCount > 0 ? $"💬 ({msgCount} messages)" : "✨ (New chat)";
                    partnerOptions.Add($"{roleIcon} {p.Username} [{p.Role}] {countTag}");
                }
                partnerOptions.Add("🔙 Back to Dashboard");

                string selected = PromptChoice(
                    isGuest ? "🩺 Pick a Professional to chat with:" : "🌱 Pick a Guest to chat with:",
                    partnerOptions);

                if (selected.Contains("Back to Dashboard")) return;

                User partner = partners[partnerOptions.IndexOf(selected)];
                OpenChatThreadWith(partner);
            }
        }

        private static void OpenChatThreadWith(User partner)
        {
            while (true)
            {
                var thread = privateMessages
                    .Where(m =>
                        (m.Sender.Equals(CurrentSessionUser.Username, StringComparison.OrdinalIgnoreCase) && m.Receiver.Equals(partner.Username, StringComparison.OrdinalIgnoreCase)) ||
                        (m.Sender.Equals(partner.Username, StringComparison.OrdinalIgnoreCase) && m.Receiver.Equals(CurrentSessionUser.Username, StringComparison.OrdinalIgnoreCase)))
                    .OrderBy(m => m.DateSent)
                    .ToList();

                DrawHeader($"Chat with {partner.Username}", () =>
                {
                    if (thread.Count == 0)
                    {
                        WriteCenteredMarkup($"[grey]💌 No messages with {Markup.Escape(partner.Username)} yet. Say hi below![/]");
                        AnsiConsole.WriteLine();
                        return;
                    }

                    foreach (var msg in thread)
                    {
                        bool isMine = msg.Sender.Equals(CurrentSessionUser.Username, StringComparison.OrdinalIgnoreCase);
                        string senderLabel = isMine ? $"✨ You ({msg.Sender})" : $"🩺 {msg.Sender} ({msg.SenderRole})";
                        string lockTag = msg.IsLockedArchive ? " • [red]🔒 LOCKED[/]" : "";
                        Color borderColor = isMine ? Color.Cyan1 : Color.Green;

                        var bubble = new Panel($"[white]{Markup.Escape(msg.Content)}[/]")
                            .Header($"[bold {(isMine ? "cyan" : "green")}]{Markup.Escape(senderLabel)}[/] • [yellow]🕒 {Markup.Escape(msg.DateSent)}[/]{lockTag}")
                            .Border(BoxBorder.Rounded)
                            .BorderColor(borderColor)
                            .Padding(1, 0);

                        AnsiConsole.Write(Align.Center(bubble));
                    }
                    AnsiConsole.WriteLine();
                });

                string action = PromptChoice("💬 What would you like to do?", new[]
                {
                    "✉️ Send a Message",
                    "🔄 Refresh Chat",
                    "🔙 Back to List"
                });

                if (action.Contains("Back to List")) break;
                if (action.Contains("Refresh")) continue;

                if (action.Contains("Send a Message"))
                {
                    string messageText = PromptText($"✉️ Message to {partner.Username}:");
                    if (string.IsNullOrWhiteSpace(messageText)) continue;

                    string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
                    privateMessages.Add(new PrivateMessage(
                        CurrentSessionUser.Username,
                        CurrentSessionUser.Role,
                        partner.Username,
                        timestamp,
                        messageText,
                        isLockedArchive: false));

                    SaveData();
                    WriteCenteredMarkup("[bold green]💌 Sent![/]");
                    Thread.Sleep(600);
                }
            }
        }

        private static void RunFreedomWallModule()
        {
            while (true)
            {
                var mainPosts = freedomWallPosts
                    .Where(p => p.ParentId.Equals("ROOT", StringComparison.OrdinalIgnoreCase))
                    .OrderByDescending(p => p.DatePosted)
                    .ThenByDescending(p => p.PostId)
                    .ToList();

                DrawHeader("🕊️ Freedom Wall", () =>
                {
                    if (mainPosts.Count == 0)
                    {
                        WriteCenteredMarkup("[yellow]🌸 Nothing posted yet. Be the first to share![/]");
                        AnsiConsole.WriteLine();
                        return;
                    }

                    foreach (var post in mainPosts)
                    {
                        string roleColor = post.AuthorRole.Contains("Admin") ? "yellow"
                            : post.AuthorRole.Contains("Professional") ? "green"
                            : "cyan";

                        string roleEmoji = post.AuthorRole.Contains("Admin") ? "🛠️"
                            : post.AuthorRole.Contains("Professional") ? "🩺"
                            : "🌱";

                        string lockBadge = post.IsLockedArchive ? " • [red]🔒 LOCKED[/]" : " • [green]✨ NEW[/]";

                        var replies = freedomWallPosts
                            .Where(r => r.ParentId.Equals(post.PostId, StringComparison.OrdinalIgnoreCase))
                            .OrderBy(r => r.DatePosted)
                            .ThenBy(r => r.PostId)
                            .ToList();

                        string bodyMarkup = $"[bold white]\"{Markup.Escape(post.Content)}\"[/]";

                        if (replies.Count > 0)
                        {
                            bodyMarkup += "\n\n[dim]💬 Replies:[/]";
                            foreach (var rep in replies)
                            {
                                string repColor = rep.AuthorRole.Contains("Admin") ? "yellow"
                                    : rep.AuthorRole.Contains("Professional") ? "green"
                                    : "cyan";
                                string repEmoji = rep.AuthorRole.Contains("Admin") ? "🛠️"
                                    : rep.AuthorRole.Contains("Professional") ? "🩺"
                                    : "🌱";
                                string repLock = rep.IsLockedArchive ? " [red]🔒[/]" : "";
                                bodyMarkup += $"\n  [bold {repColor}]↳ {repEmoji} {Markup.Escape(rep.Author)}[/] [dim]({Markup.Escape(rep.AuthorRole)} • {Markup.Escape(rep.DatePosted)})[/]{repLock}: [white]{Markup.Escape(rep.Content)}[/]";
                            }
                        }

                        var card = new Panel(bodyMarkup)
                            .Header($"[bold white][[{Markup.Escape(post.PostId)}]][/] [bold {roleColor}]{roleEmoji} {Markup.Escape(post.Author)}[/] ([{roleColor}]{Markup.Escape(post.AuthorRole)}[/]) • [grey]📅 {Markup.Escape(post.DatePosted)}[/]{lockBadge}")
                            .Border(BoxBorder.Rounded)
                            .BorderColor(post.AuthorRole.Contains("Admin") ? Color.Yellow : post.AuthorRole.Contains("Professional") ? Color.Green : Color.Cyan1)
                            .Padding(1, 0);

                        AnsiConsole.Write(Align.Center(card));
                    }
                    AnsiConsole.WriteLine();
                });

                var menuOptions = new List<string>
                {
                    "✍️ Write a New Post",
                    "💬 Reply to a Post"
                };

                if (CurrentSessionUser is AdminUser)
                {
                    menuOptions.Add(IsProgDev()
                        ? "🗑️ Delete Any Post (ProgDev Override)"
                        : "🗑️ Delete a New Post (Admin)");
                }

                menuOptions.Add("🔙 Back to Dashboard");

                string action = PromptChoice("🕊️ Freedom Wall Options:", menuOptions);

                if (action.Contains("Back to Dashboard")) break;

                if (action.Contains("Write a New Post"))
                {
                    string displayAuthor = CurrentSessionUser.Username;

                    if (CurrentSessionUser is GuestUser)
                    {
                        string identityChoice = PromptChoice("🎭 Post as:", new[]
                        {
                            $"🌱 {CurrentSessionUser.Username}",
                            "🥷 Anonymous",
                            "🔙 Back"
                        });

                        if (identityChoice.Contains("Back")) continue;
                        if (identityChoice.Contains("Anonymous")) displayAuthor = "Anonymous";
                    }

                    string content = PromptText("🌸 Share your thoughts:");
                    if (string.IsNullOrWhiteSpace(content)) continue;

                    string newId = $"FW-{(freedomWallPosts.Count + 1):D3}";
                    string today = DateTime.Now.ToString("yyyy-MM-dd");

                    freedomWallPosts.Add(new FreedomWallPost(
                        newId,
                        "ROOT",
                        displayAuthor,
                        CurrentSessionUser.Role,
                        today,
                        content,
                        isLockedArchive: false));

                    SaveData();
                    WriteCenteredMarkup("[bold green]✨ Posted to the Freedom Wall![/]");
                    Thread.Sleep(700);
                }
                else if (action.Contains("Reply to a Post"))
                {
                    if (mainPosts.Count == 0)
                    {
                        WriteCenteredMarkup("[yellow]🌱 No posts to reply to yet.[/]");
                        Pause();
                        continue;
                    }

                    var postChoices = mainPosts.Select(p =>
                    {
                        string preview = p.Content.Length > 45 ? p.Content.Substring(0, 45) + "..." : p.Content;
                        return $"[{p.PostId}] {p.Author} ({p.AuthorRole}): {preview}";
                    }).ToList();
                    postChoices.Add("🔙 Back");

                    string picked = PromptChoice("💬 Pick a post to reply to:", postChoices);
                    if (picked.Contains("Back")) continue;

                    FreedomWallPost targetPost = mainPosts[postChoices.IndexOf(picked)];

                    string replyAuthor = CurrentSessionUser.Username;
                    if (CurrentSessionUser is GuestUser)
                    {
                        string idChoice = PromptChoice("🎭 Reply as:", new[]
                        {
                            $"🌱 {CurrentSessionUser.Username}",
                            "🥷 Anonymous",
                            "🔙 Back"
                        });
                        if (idChoice.Contains("Back")) continue;
                        if (idChoice.Contains("Anonymous")) replyAuthor = "Anonymous";
                    }

                    string replyText = PromptText($"💛 Your reply to {targetPost.Author}:");
                    if (string.IsNullOrWhiteSpace(replyText)) continue;

                    string replyId = $"FW-{(freedomWallPosts.Count + 1):D3}";
                    string today = DateTime.Now.ToString("yyyy-MM-dd");

                    freedomWallPosts.Add(new FreedomWallPost(
                        replyId,
                        targetPost.PostId,
                        replyAuthor,
                        CurrentSessionUser.Role,
                        today,
                        replyText,
                        isLockedArchive: false));

                    SaveData();
                    WriteCenteredMarkup("[bold green]💬 Reply sent![/]");
                    Thread.Sleep(700);
                }
                else if (action.Contains("Delete a New Post") || action.Contains("Delete Any Post"))
                {
                    var deletablePosts = IsProgDev()
                        ? freedomWallPosts.ToList()
                        : freedomWallPosts.Where(p => !p.IsLockedArchive).ToList();

                    if (deletablePosts.Count == 0)
                    {
                        WriteCenteredMarkup("[yellow]🔒 No posts available to delete.[/]");
                        Pause();
                        continue;
                    }

                    var modChoices = deletablePosts.Select(p =>
                    {
                        string lockTag = p.IsLockedArchive ? "[🔒 LOCKED] " : "";
                        string typeTag = p.ParentId == "ROOT" ? "POST" : $"REPLY to {p.ParentId}";
                        string preview = p.Content.Length > 35 ? p.Content.Substring(0, 35) + "..." : p.Content;
                        return $"{lockTag}[{p.PostId}] ({typeTag}) {p.Author}: {preview}";
                    }).ToList();
                    modChoices.Add("🔙 Back");

                    string target = PromptChoice("🗑️ Pick post to delete:", modChoices);
                    if (target.Contains("Back")) continue;

                    FreedomWallPost toRemove = deletablePosts[modChoices.IndexOf(target)];
                    freedomWallPosts.Remove(toRemove);

                    if (toRemove.ParentId == "ROOT")
                    {
                        if (IsProgDev())
                            freedomWallPosts.RemoveAll(r => r.ParentId == toRemove.PostId);
                        else
                            freedomWallPosts.RemoveAll(r => r.ParentId == toRemove.PostId && !r.IsLockedArchive);
                    }

                    SaveData();
                    WriteCenteredMarkup("[bold red]🗑️ Deleted.[/]");
                    Thread.Sleep(700);
                }
            }
        }

        private static List<MoodRecord> FilterAccountAndYear(out string filterLabel)
        {
            var userChoices = new List<string> { $"👥 All Users ({systemUsers.Count})" };
            userChoices.AddRange(systemUsers.Select(u =>
                $"{u.Username} ({u.Role}) {(u.IsProtected ? "[🔒 LOCKED]" : "[✨ NEW]")}"));
            userChoices.Add("🔙 Back");

            string selectedOption = PromptChoice("🔍 Pick a user:", userChoices);
            if (selectedOption.Contains("Back"))
            {
                filterLabel = "";
                return null;
            }

            string selectedUser = selectedOption.Contains("All Users")
                ? "All Users"
                : selectedOption.Split(' ')[0];

            string selectedYear = PromptChoice("📅 Pick a year:", new[]
            {
                "🗓️ All Years (2024 - 2026)",
                "2026",
                "2025",
                "2024",
                "🔙 Back"
            });

            if (selectedYear.Contains("Back"))
            {
                filterLabel = "";
                return null;
            }

            IEnumerable<MoodRecord> query = moodHistory;
            if (selectedUser != "All Users")
            {
                query = query.Where(m => m.Username.Equals(selectedUser, StringComparison.OrdinalIgnoreCase));
            }
            if (!selectedYear.Contains("All"))
            {
                query = query.Where(m => m.DateLogged.StartsWith(selectedYear));
            }

            filterLabel = $"{selectedOption} • {selectedYear}";
            return query.ToList();
        }

        private static void DisplayDataTable()
        {
            if (!(CurrentSessionUser is AdminUser))
            {
                DrawHeader("Access Denied", () =>
                {
                    WriteCenteredMarkup("[bold red]🚫 Only Admin (ProgDev) can open this table.[/]");
                });
                Pause();
                return;
            }

            DrawHeader("3-Year Mood Records");

            var filtered = FilterAccountAndYear(out string filterLabel);
            if (filtered == null) return;

            if (filtered.Count == 0)
            {
                DrawHeader("3-Year Mood Records", () =>
                {
                    WriteCenteredMarkup($"[yellow]🔍 No records found for {Markup.Escape(filterLabel)}.[/]");
                });
                Pause();
                return;
            }

            DrawHeader("3-Year Mood Records", () =>
            {
                var table = new Table()
                    .Border(TableBorder.Rounded)
                    .BorderColor(Color.Cyan1)
                    .Title($"[bold cyan]📋 Mood Logs ({Markup.Escape(filterLabel)}) — {filtered.Count} Records[/]");

                table.AddColumn("[bold yellow]#[/]");
                table.AddColumn("[bold yellow]👤 User[/]");
                table.AddColumn("[bold yellow]🏷️ Role[/]");
                table.AddColumn("[bold yellow]📅 Date[/]");
                table.AddColumn("[bold yellow]💭 Mood[/]");
                table.AddColumn("[bold yellow]📝 Note[/]");
                table.AddColumn("[bold yellow]🔒 Status[/]");

                var ordered = filtered.OrderByDescending(x => x.DateLogged).ThenBy(x => x.Username).ToList();
                for (int i = 0; i < ordered.Count; i++)
                {
                    var m = ordered[i];
                    var acct = systemUsers.FirstOrDefault(u => u.Username.Equals(m.Username, StringComparison.OrdinalIgnoreCase));
                    string roleText = acct != null ? acct.Role : "User";
                    string lockStatus = m.IsLockedArchive ? "[red]🔒 LOCKED[/]" : "[green]✨ NEW[/]";

                    table.AddRow(
                        (i + 1).ToString(),
                        Markup.Escape(m.Username),
                        $"[grey]{Markup.Escape(roleText)}[/]",
                        Markup.Escape(m.DateLogged),
                        $"[cyan]{Markup.Escape(m.Emotion)}[/]",
                        Markup.Escape(string.IsNullOrWhiteSpace(m.Note) ? "-" : m.Note),
                        lockStatus
                    );
                }

                AnsiConsole.Write(Align.Center(table));
            });
            Pause();
        }

        private static void DisplayMoodBarChart()
        {
            DrawHeader("Mood Chart");

            var filtered = FilterAccountAndYear(out string filterLabel);
            if (filtered == null) return;

            if (filtered.Count == 0)
            {
                DrawHeader("Mood Chart", () =>
                {
                    WriteCenteredMarkup($"[yellow]📊 No mood logs found for {Markup.Escape(filterLabel)}.[/]");
                });
                Pause();
                return;
            }

            var grouped = filtered
                .GroupBy(m => m.Emotion.Trim())
                .OrderByDescending(g => g.Count())
                .ToList();

            Color[] palette =
            {
                Color.Green, Color.Cyan1, Color.Yellow, Color.Blue,
                Color.Magenta1, Color.Orange1, Color.SpringGreen1
            };

            DrawHeader("Mood Chart", () =>
            {
                var chart = new BarChart()
                    .Width(65)
                    .Label($"[bold underline cyan]📊 Mood Count - {Markup.Escape(filterLabel)} ({filtered.Count} Logs)[/]")
                    .CenterLabel();

                for (int i = 0; i < grouped.Count; i++)
                {
                    string label = Markup.Escape(grouped[i].Key);
                    int count = grouped[i].Count();
                    Color barColor = palette[i % palette.Length];
                    chart.AddItem(label, count, barColor);
                }

                AnsiConsole.WriteLine();
                AnsiConsole.Write(Align.Center(chart));
            });
            Pause();
        }

        private static void ShowPrivacyNotice()
        {
            DrawHeader("Privacy & Safety Rules", () =>
            {
                var panel = new Panel(
                    "[bold white]🛡️ How Hinga Keeps Your Records Safe:[/]\n\n" +
                    "1. [cyan]🔒 Protected 3-Year Records (2024–2026):[/] Past records for all 20 starter accounts are locked unless unlocked by ProgDev.\n" +
                    "2. [cyan]📂 Read-Only Files:[/] All data files are locked while Hinga is open so nothing gets lost or altered externally.\n" +
                    "3. [cyan]🩺 Support Note:[/] Hinga is for daily reflection and guidance, not medical emergencies.")
                    .Header("[bold yellow]📜 Privacy & Safety[/]")
                    .Border(BoxBorder.Rounded)
                    .BorderColor(Color.Yellow)
                    .Padding(2, 1);

                AnsiConsole.Write(Align.Center(panel));
            });
            Pause();
        }

        private static void RunInteractiveBreathing()
        {
            DrawHeader("🫧 4-4-4 Breathing");
            string start = PromptChoice("🌿 Ready for 3 rounds of calm breathing?", new[]
            {
                "🌬️ Start Breathing",
                "🔙 Back to Dashboard"
            });

            if (!start.Contains("Start")) return;

            for (int cycle = 1; cycle <= 3; cycle++)
            {
                DrawHeader($"🫧 Breathing (Round {cycle} of 3)", () =>
                {
                    WriteCenteredMarkup("[bold white]🌸 Follow the bar below. Relax your shoulders.[/]");
                    AnsiConsole.WriteLine();
                });

                AnsiConsole.Progress()
                    .AutoClear(false)
                    .Columns(new ProgressColumn[]
                    {
                        new TaskDescriptionColumn(),
                        new ProgressBarColumn
                        {
                            Width = 42,
                            CompletedStyle = new Style(Color.Green),
                            RemainingStyle = new Style(Color.Grey23)
                        },
                        new PercentageColumn()
                    })
                    .Start(ctx =>
                    {
                        var task = ctx.AddTask("[bold green]🌬️ Breathe In...[/]", maxValue: 40);

                        for (int i = 0; i < 40; i++)
                        {
                            task.Increment(1);
                            Thread.Sleep(100);
                        }

                        task.Description = "[bold yellow]✨ Hold...[/]";
                        for (int i = 0; i < 40; i++)
                        {
                            Thread.Sleep(100);
                        }

                        task.Description = "[bold cyan]🍃 Breathe Out...[/]";
                        for (int i = 0; i < 40; i++)
                        {
                            task.Increment(-1);
                            Thread.Sleep(100);
                        }
                    });
            }

            DrawHeader("All Done", () =>
            {
                var donePanel = new Panel("[bold green]🎉 3 Rounds Done![/]\n[white]🌿 Take a moment before going back to your day.[/]")
                    .Border(BoxBorder.Rounded)
                    .BorderColor(Color.Green)
                    .Padding(2, 1);
                AnsiConsole.Write(Align.Center(donePanel));
            });
            Pause();
        }

        private static void SubmitUserFeedback()
        {
            DrawHeader("📬 Send Feedback");
            string category = PromptChoice("🏷️ Pick a topic:", new[]
            {
                "💡 New Idea",
                "🐛 Report a Bug",
                "🎨 Design Suggestion",
                "💬 General Note",
                "🔙 Back"
            });

            if (category.Contains("Back")) return;

            string msg = PromptText("✍️ Write your feedback:");
            if (string.IsNullOrWhiteSpace(msg)) return;

            string today = DateTime.Now.ToString("yyyy-MM-dd");
            feedbackList.Add(new UserFeedback(CurrentSessionUser.Username, today, category, msg, "Pending", isLockedArchive: false));
            SaveData();

            WriteCenteredMarkup("[bold green]💖 Thank you! Sent to the Admin team.[/]");
            Pause();
        }

        private static string EvaluateAssessedMood(string threeWordsAndWhy, int intensityScore, string mentalBurden, string emotionalNeed, string overallTrend)
        {
            string combined = $"{threeWordsAndWhy} {mentalBurden}".ToLowerInvariant();

            bool hasAnxious = combined.Contains("anxious") || combined.Contains("nervous") || combined.Contains("worried") ||
                              combined.Contains("scared") || combined.Contains("panic") || combined.Contains("fear") ||
                              combined.Contains("uneasy") || combined.Contains("tense");

            bool hasOverwhelmed = combined.Contains("overwhelmed") || combined.Contains("stressed") || combined.Contains("pressure") ||
                                  combined.Contains("heavy") || combined.Contains("too much") || combined.Contains("burnout") ||
                                  combined.Contains("drowning") || combined.Contains("crushed");

            bool hasTired = combined.Contains("tired") || combined.Contains("exhausted") || combined.Contains("drained") ||
                            combined.Contains("sleepy") || combined.Contains("fatigue") || combined.Contains("weary");

            bool hasGrateful = combined.Contains("grateful") || combined.Contains("thankful") || combined.Contains("blessed") ||
                               combined.Contains("appreciated");

            bool hasHopeful = combined.Contains("hopeful") || combined.Contains("excited") || combined.Contains("motivated") ||
                              combined.Contains("optimistic") || combined.Contains("ready") || combined.Contains("determined");

            bool hasHappy = combined.Contains("happy") || combined.Contains("joy") || combined.Contains("great") ||
                            combined.Contains("good") || combined.Contains("cheerful") || combined.Contains("proud");

            bool hasCalm = combined.Contains("calm") || combined.Contains("peaceful") || combined.Contains("relaxed") ||
                           combined.Contains("okay") || combined.Contains("steady") || combined.Contains("fine");

            // Low emotional well-being (1–4)
            if (intensityScore <= 4)
            {
                if (hasOverwhelmed || intensityScore <= 2) return "🌧️ Overwhelmed";
                if (hasAnxious || emotionalNeed.Contains("Reassurance") || emotionalNeed.Contains("Understanding")) return "😰 Anxious";
                if (hasTired || emotionalNeed.Contains("Rest")) return "😴 Tired";
                return "🌧️ Overwhelmed";
            }

            // Moderate emotional well-being (5–6)
            if (intensityScore <= 6)
            {
                if (overallTrend.Contains("Worse"))
                {
                    if (hasAnxious) return "😰 Anxious";
                    if (hasOverwhelmed) return "🌧️ Overwhelmed";
                    return "😴 Tired";
                }
                if (hasAnxious) return "😰 Anxious";
                if (hasTired || emotionalNeed.Contains("Rest")) return "😴 Tired";
                if (emotionalNeed.Contains("Motivation") || overallTrend.Contains("Better") || hasHopeful) return "🌱 Hopeful";
                return "🍃 Calm";
            }

            // High emotional well-being (7–10)
            if (hasGrateful) return "💛 Grateful";
            if (hasHopeful || emotionalNeed.Contains("Motivation")) return "🌱 Hopeful";
            if (intensityScore >= 9 || hasHappy || overallTrend.Contains("Better")) return "😊 Happy";
            if (hasCalm) return "🍃 Calm";
            return "🍃 Calm";
        }

        private static void RunMoodAssessment()
        {
            DrawHeader("💭 Mood Assessment Check-In");
            string dateInput = PromptDate();
            if (dateInput == null) return;

            // Question 1: Emotional Awareness
            DrawHeader("💭 Mood Check-In (1 of 5 • Emotional Awareness)", () =>
            {
                var q1Panel = new Panel(
                    "[bold white]\"If you had to describe what you're feeling right now using three words,\nwhat would they be, and why?\"[/]")
                    .Header("[bold cyan]🪞 Question 1 • Emotional Awareness[/]")
                    .Border(BoxBorder.Rounded)
                    .BorderColor(Color.Cyan1)
                    .Padding(2, 1);
                AnsiConsole.Write(Align.Center(q1Panel));
                AnsiConsole.WriteLine();
            });
            string q1Answer = PromptText("✍️ Your three words and why:");
            if (string.IsNullOrWhiteSpace(q1Answer)) return;

            // Question 2: Emotional Intensity
            int intensityScore = 0;
            while (true)
            {
                DrawHeader("💭 Mood Check-In (2 of 5 • Emotional Intensity)", () =>
                {
                    var q2Panel = new Panel(
                        "[bold white]\"On a scale of 1–10, how emotionally okay do you feel today,\nand what makes you choose that number?\"[/]")
                        .Header("[bold cyan]🌡️ Question 2 • Emotional Intensity[/]")
                        .Border(BoxBorder.Rounded)
                        .BorderColor(Color.Cyan1)
                        .Padding(2, 1);
                    AnsiConsole.Write(Align.Center(q2Panel));
                    AnsiConsole.WriteLine();
                });

                string scoreInput = PromptText("🔢 Rate how okay you feel today (1 to 10):");
                if (string.IsNullOrWhiteSpace(scoreInput)) return;

                if (int.TryParse(scoreInput.Trim(), out intensityScore) && intensityScore >= 1 && intensityScore <= 10)
                {
                    break;
                }

                WriteCenteredMarkup("[bold red]⚠️ Please enter a whole number from 1 to 10.[/]");
                Thread.Sleep(900);
            }

            string q2Reason = PromptText($"📝 What made you choose {intensityScore}/10?");
            if (string.IsNullOrWhiteSpace(q2Reason)) return;

            // Question 3: Mental and Emotional Burden
            DrawHeader("💭 Mood Check-In (3 of 5 • Mental & Emotional Burden)", () =>
            {
                var q3Panel = new Panel(
                    "[bold white]\"Is there something currently occupying your mind that you find\ndifficult to stop thinking about?\"[/]")
                    .Header("[bold cyan]🧠 Question 3 • Mental & Emotional Burden[/]")
                    .Border(BoxBorder.Rounded)
                    .BorderColor(Color.Cyan1)
                    .Padding(2, 1);
                AnsiConsole.Write(Align.Center(q3Panel));
                AnsiConsole.WriteLine();
            });
            string q3Answer = PromptText("✍️ Share what is on your mind:");
            if (string.IsNullOrWhiteSpace(q3Answer)) return;

            // Question 4: Emotional Needs
            DrawHeader("💭 Mood Check-In (4 of 5 • Emotional Needs)", () =>
            {
                var q4Panel = new Panel(
                    "[bold white]\"What do you feel you need the most right now:\nunderstanding, reassurance, motivation, rest, connection, or personal space?\"[/]")
                    .Header("[bold cyan]🤍 Question 4 • Emotional Needs[/]")
                    .Border(BoxBorder.Rounded)
                    .BorderColor(Color.Cyan1)
                    .Padding(2, 1);
                AnsiConsole.Write(Align.Center(q4Panel));
                AnsiConsole.WriteLine();
            });
            string q4Need = PromptChoice("🌿 Pick what you need most right now:", new[]
            {
                "🫶 Understanding",
                "🤍 Reassurance",
                "🔥 Motivation",
                "🛌 Rest",
                "🤝 Connection",
                "🫧 Personal Space",
                "🔙 Cancel Check-In"
            });
            if (q4Need.Contains("Cancel")) return;

            // Question 5: Overall Emotional State
            DrawHeader("💭 Mood Check-In (5 of 5 • Overall Emotional State)", () =>
            {
                var q5Panel = new Panel(
                    "[bold white]\"Compared to how you usually feel, would you say you're feeling\nbetter, the same, or worse lately? What do you think has contributed to that?\"[/]")
                    .Header("[bold cyan]📈 Question 5 • Overall Emotional State[/]")
                    .Border(BoxBorder.Rounded)
                    .BorderColor(Color.Cyan1)
                    .Padding(2, 1);
                AnsiConsole.Write(Align.Center(q5Panel));
                AnsiConsole.WriteLine();
            });
            string q5Trend = PromptChoice("📊 How have you been feeling lately compared to usual?", new[]
            {
                "☀️ Better",
                "🌤️ The Same",
                "🌧️ Worse",
                "🔙 Cancel Check-In"
            });
            if (q5Trend.Contains("Cancel")) return;

            string q5Reason = PromptText("✍️ What do you think has contributed to that?");
            if (string.IsNullOrWhiteSpace(q5Reason)) return;

            // Assess exact mood from responses
            string assessedMood = EvaluateAssessedMood(q1Answer, intensityScore, q3Answer, q4Need, q5Trend);
            string structuredNote =
                $"[3 Words]: {q1Answer} | [Score]: {intensityScore}/10 ({q2Reason}) | " +
                $"[On Mind]: {q3Answer} | [Need]: {q4Need} | [Lately]: {q5Trend} ({q5Reason})";

            moodHistory.Add(new MoodRecord(CurrentSessionUser.Username, dateInput, assessedMood, structuredNote, isLockedArchive: false));
            SaveData();

            DrawHeader("✨ Mood Assessment Result", () =>
            {
                var resultPanel = new Panel(
                    $"[bold white]🎯 Assessed Mood:[/] [bold cyan]{Markup.Escape(assessedMood)}[/]\n" +
                    $"[bold white]🌡️ Well-Being Score:[/] [yellow]{intensityScore}/10[/] ({Markup.Escape(q5Trend)})\n" +
                    $"[bold white]🤍 Primary Need:[/] [green]{Markup.Escape(q4Need)}[/]\n" +
                    $"[bold white]🪞 Three Words:[/] [white]{Markup.Escape(q1Answer)}[/]")
                    .Header("[bold green]💖 Check-In Complete & Saved[/]")
                    .Border(BoxBorder.Rounded)
                    .BorderColor(Color.Green)
                    .Padding(2, 1);

                AnsiConsole.Write(Align.Center(resultPanel));
            });
            Pause();
        }

        private static void RunGuestMenu()
        {
            while (true)
            {
                DrawHeader("🌱 Guest Dashboard", RenderWellnessHUD);
                string choice = PromptChoice("✨ What would you like to do?", new[]
                {
                    "1. 💭 Mood Check-In",
                    "2. 📖 Write in Journal",
                    "3. 🗑️ Delete a Journal Entry (Editable Only)",
                    "4. 🫧 4-4-4 Breathing Exercise",
                    "5. 👣 One Small Step (Quick Tip)",
                    "6. 🕰️ My Mood & Journal History",
                    "7. 💛 My Mood Summary",
                    "8. 💌 Private Chat (With Professionals)",
                    "9. 🩺 Advice Notes from Professionals",
                    "10. 🕊️ Freedom Wall",
                    "11. 🌻 Coping Tips Wall",
                    "12. 📞 Help & Crisis Hotlines",
                    "13. 📬 Send Feedback",
                    "14. 🚪 Log Out"
                });

                if (choice.StartsWith("14.")) break;

                if (choice.StartsWith("1."))
                {
                    RunMoodAssessment();
                }
                else if (choice.StartsWith("2."))
                {
                    DrawHeader("📖 Write in Journal");
                    string dateInput = PromptDate();
                    if (dateInput == null) continue;

                    string content = PromptText("✍️ Write your journal entry:");
                    if (string.IsNullOrWhiteSpace(content)) continue;

                    journalHistory.Add(new JournalEntry(CurrentSessionUser.Username, dateInput, content, isLockedArchive: false));
                    SaveData();

                    WriteCenteredMarkup("[bold green]📖 Journal saved![/]");
                    Pause();
                }
                else if (choice.StartsWith("3."))
                {
                    DrawHeader("🗑️ Delete Journal Entry");
                    var myJournals = journalHistory
                        .Where(j => j.Username.Equals(CurrentSessionUser.Username, StringComparison.OrdinalIgnoreCase))
                        .ToList();

                    if (myJournals.Count == 0)
                    {
                        WriteCenteredMarkup("[yellow]📖 You have no journal entries yet.[/]");
                        Pause();
                        continue;
                    }

                    var options = myJournals
                        .Select((j, idx) =>
                        {
                            string tag = j.IsLockedArchive ? "[🔒 LOCKED]" : "[✨ EDITABLE]";
                            string preview = j.Content.Length > 40 ? j.Content.Substring(0, 40) + "..." : j.Content;
                            return $"{idx + 1}. {tag} [{j.DateLogged}] {preview}";
                        })
                        .ToList();
                    options.Add("🔙 Back");

                    string selected = PromptChoice("🗑️ Pick an entry to delete:", options);
                    if (selected.Contains("Back")) continue;

                    int index = options.IndexOf(selected);
                    var targetJournal = myJournals[index];

                    if (targetJournal.IsLockedArchive)
                    {
                        WriteCenteredMarkup("[bold red]🔒 Locked 3-year entries cannot be deleted unless unlocked by ProgDev.[/]");
                        Pause();
                        continue;
                    }

                    string confirm = PromptChoice("⚠️ Delete this entry permanently?", new[] { "🗑️ Yes, Delete", "💚 Keep It" });
                    if (confirm.Contains("Yes, Delete"))
                    {
                        journalHistory.Remove(targetJournal);
                        SaveData();
                        WriteCenteredMarkup("[bold green]🗑️ Entry deleted.[/]");
                    }
                    Pause();
                }
                else if (choice.StartsWith("4."))
                {
                    RunInteractiveBreathing();
                }
                else if (choice.StartsWith("5."))
                {
                    DrawHeader("👣 One Small Step");
                    string need = PromptChoice("🌿 What do you need right now?", new[]
                    {
                        "🧘 A quick body break",
                        "📋 Help clearing my mind",
                        "🤝 To talk to someone",
                        "🔙 Back"
                    });

                    if (need.Contains("Back")) continue;

                    string suggestion = need.Contains("break")
                        ? "💧 Drink a glass of water, stand up, and stretch your shoulders for 2 minutes."
                        : need.Contains("mind")
                            ? "📝 Write down your top 3 tasks and pick just ONE small step to start."
                            : "💌 Send a short message to a friend, classmate, or family member today.";

                    DrawHeader("👣 One Small Step", () =>
                    {
                        AnsiConsole.Write(Align.Center(new Panel($"[bold white]{suggestion}[/]").Header("[green]✨ Try This[/]").Border(BoxBorder.Rounded).Padding(1, 0)));
                    });
                    Pause();
                }
                else if (choice.StartsWith("6."))
                {
                    DrawHeader("🕰️ My History", () =>
                    {
                        var moodRule = new Rule("[yellow]💭 Mood Logs[/]") { Justification = Justify.Center };
                        AnsiConsole.Write(moodRule);

                        var myMoods = moodHistory.Where(m => m.Username.Equals(CurrentSessionUser.Username, StringComparison.OrdinalIgnoreCase)).OrderByDescending(m => m.DateLogged).ToList();
                        if (myMoods.Count == 0) WriteCenteredMarkup("[grey]🌱 No mood logs yet.[/]");
                        else foreach (var m in myMoods) m.DisplayRecord();

                        AnsiConsole.WriteLine();
                        var journalRule = new Rule("[cyan]📖 Journal Entries[/]") { Justification = Justify.Center };
                        AnsiConsole.Write(journalRule);

                        var myJournals = journalHistory.Where(j => j.Username.Equals(CurrentSessionUser.Username, StringComparison.OrdinalIgnoreCase)).OrderByDescending(j => j.DateLogged).ToList();
                        if (myJournals.Count == 0) WriteCenteredMarkup("[grey]📖 No journal entries yet.[/]");
                        else foreach (var j in myJournals) j.DisplayRecord();
                    });
                    Pause();
                }
                else if (choice.StartsWith("7."))
                {
                    ShowPersonalWellnessInsights(CurrentSessionUser.Username);
                }
                else if (choice.StartsWith("8."))
                {
                    RunPrivateConversationModule();
                }
                else if (choice.StartsWith("9."))
                {
                    DrawHeader("🩺 Advice from Professionals", () =>
                    {
                        var myAdvice = clinicalAdviceList
                            .Where(a => a.TargetGuest.Equals(CurrentSessionUser.Username, StringComparison.OrdinalIgnoreCase) || a.TargetGuest.Equals("All", StringComparison.OrdinalIgnoreCase))
                            .OrderByDescending(a => a.DateGiven)
                            .ToList();

                        if (myAdvice.Count == 0)
                        {
                            WriteCenteredMarkup("[yellow]💌 No advice notes yet.[/]");
                        }
                        else
                        {
                            foreach (var adv in myAdvice)
                            {
                                string badge = adv.IsLockedArchive ? " • [red]🔒 LOCKED[/]" : "";
                                var p = new Panel($"[white]{Markup.Escape(adv.AdviceText)}[/]")
                                    .Header($"[bold green]🩺 From: {Markup.Escape(adv.ProfessionalName)}[/] • [yellow]📅 {Markup.Escape(adv.DateGiven)}[/]{badge}")
                                    .Border(BoxBorder.Rounded)
                                    .BorderColor(Color.Green)
                                    .Padding(1, 0);
                                AnsiConsole.Write(Align.Center(p));
                            }
                        }
                    });
                    Pause();
                }
                else if (choice.StartsWith("10."))
                {
                    RunFreedomWallModule();
                }
                else if (choice.StartsWith("11."))
                {
                    DrawHeader("🌻 Coping Tips Wall");
                    string wallAction = PromptChoice("🌻 Coping Tips Options:", new[]
                    {
                        "📖 Read Tips",
                        "✨ Share a Tip",
                        "🔙 Back"
                    });

                    if (wallAction.Contains("Read Tips"))
                    {
                        DrawHeader("🌻 Coping Tips Wall", () =>
                        {
                            foreach (var tip in communityTips)
                            {
                                string badge = tip.IsLockedArchive ? " [red](🔒 LOCKED)[/]" : "";
                                var p = new Panel($"[white]\"{Markup.Escape(tip.Tip)}\"[/]\n[grey]— 🌱 Shared by {Markup.Escape(tip.Author)}[/]{badge}")
                                    .Border(BoxBorder.Rounded)
                                    .Padding(1, 0);
                                AnsiConsole.Write(Align.Center(p));
                            }
                        });
                        Pause();
                    }
                    else if (wallAction.Contains("Share a Tip"))
                    {
                        string tipText = PromptText("🌻 Write a helpful tip to share:");
                        if (string.IsNullOrWhiteSpace(tipText)) continue;

                        communityTips.Add(new CopingTip(CurrentSessionUser.Username, tipText, isLockedArchive: false));
                        SaveData();
                        WriteCenteredMarkup("[bold green]✨ Tip added to the wall![/]");
                        Pause();
                    }
                }
                else if (choice.StartsWith("12."))
                {
                    DrawHeader("📞 Help & Crisis Hotlines", () =>
                    {
                        var contactPanel = new Panel(
                            "[bold cyan]🩺 Dr. Clara Mendoza, MD (Psychiatrist)[/]\n" +
                            "📧 Email: c.mendoza@hingawellness.org | 🕒 Mon-Fri, 9:00 AM - 4:00 PM\n" +
                            "📱 Direct Line: (099) 999-9992\n\n" +
                            "[bold red]🆘 SafeSpace 24/7 Crisis Hotline:[/] 1234 (Toll-Free)")
                            .Border(BoxBorder.Double)
                            .BorderColor(Color.Cyan1)
                            .Padding(1, 1);
                        AnsiConsole.Write(Align.Center(contactPanel));
                        AnsiConsole.WriteLine();
                    });

                    string consult = PromptChoice("📝 Send a note to the specialist?", new[]
                    {
                        "✉️ Write a Note",
                        "🔙 Back"
                    });

                    if (consult.Contains("Write a Note"))
                    {
                        string concern = PromptText("✍️ Write what you need help with:");
                        if (string.IsNullOrWhiteSpace(concern)) continue;

                        journalHistory.Add(new JournalEntry(CurrentSessionUser.Username, DateTime.Now.ToString("yyyy-MM-dd"), $"[CONSULTATION REQUEST]: {concern}", isLockedArchive: false));
                        SaveData();
                        WriteCenteredMarkup("[bold green]✅ Note sent![/]");
                        Pause();
                    }
                }
                else if (choice.StartsWith("13."))
                {
                    SubmitUserFeedback();
                }
            }
        }

        private static void RunProfessionalMenu()
        {
            while (true)
            {
                DrawHeader("🩺 Professional Dashboard", RenderWellnessHUD);
                string choice = PromptChoice("✨ Choose an action:", new[]
                {
                    "1. 📖 Read Guest Journals",
                    "2. 💌 Private Chat (With Guests)",
                    "3. 💛 View Guest Mood Summary",
                    "4. 📝 Send Advice Note to a Guest",
                    "5. 🕊️ Freedom Wall",
                    "6. 📊 View Mood Chart (2024 - 2026)",
                    "7. 🔒 Privacy & Safety Rules",
                    "8. 🌻 Post a Tip on Coping Wall",
                    "9. 📬 Send Feedback",
                    "10. 🚪 Log Out"
                });

                if (choice.StartsWith("10.")) break;

                if (choice.StartsWith("1."))
                {
                    DrawHeader("📖 Guest Journals");
                    var guestNames = systemUsers
                        .Where(u => u is GuestUser)
                        .Select(u => u.Username)
                        .ToList();

                    var filterChoices = new List<string> { "👥 All Guests" };
                    filterChoices.AddRange(guestNames);
                    filterChoices.Add("🔙 Back");

                    string target = PromptChoice("🔍 Pick a guest:", filterChoices);
                    if (target.Contains("Back")) continue;

                    var entries = target.Contains("All Guests")
                        ? journalHistory.OrderByDescending(j => j.DateLogged).ToList()
                        : journalHistory.Where(j => j.Username.Equals(target, StringComparison.OrdinalIgnoreCase)).OrderByDescending(j => j.DateLogged).ToList();

                    DrawHeader("📖 Guest Journals", () =>
                    {
                        if (entries.Count == 0)
                        {
                            WriteCenteredMarkup("[yellow]📖 No journal entries found.[/]");
                        }
                        else
                        {
                            foreach (var j in entries) j.DisplayRecord();
                        }
                    });
                    Pause();
                }
                else if (choice.StartsWith("2."))
                {
                    RunPrivateConversationModule();
                }
                else if (choice.StartsWith("3."))
                {
                    DrawHeader("💛 Guest Mood Summary");
                    var guestChoices = systemUsers
                        .Where(u => u is GuestUser)
                        .Select(u => u.Username)
                        .ToList();
                    guestChoices.Add("🔙 Back");

                    string targetGuest = PromptChoice("🌱 Pick a guest:", guestChoices);
                    if (targetGuest.Contains("Back")) continue;

                    ShowPersonalWellnessInsights(targetGuest);
                }
                else if (choice.StartsWith("4."))
                {
                    DrawHeader("📝 Send Advice Note");
                    var guestChoices = systemUsers
                        .Where(u => u is GuestUser)
                        .Select(u => u.Username)
                        .ToList();
                    guestChoices.Add("All");
                    guestChoices.Add("🔙 Back");

                    string recipient = PromptChoice("🌱 Pick a guest:", guestChoices);
                    if (recipient.Contains("Back")) continue;

                    string adviceText = PromptText($"✍️ Write advice for {recipient}:");
                    if (string.IsNullOrWhiteSpace(adviceText)) continue;

                    string today = DateTime.Now.ToString("yyyy-MM-dd");
                    clinicalAdviceList.Add(new ProfessionalAdvice(CurrentSessionUser.Username, recipient, today, adviceText, isLockedArchive: false));
                    SaveData();

                    WriteCenteredMarkup($"[bold green]💌 Advice sent to {Markup.Escape(recipient)}![/]");
                    Pause();
                }
                else if (choice.StartsWith("5."))
                {
                    RunFreedomWallModule();
                }
                else if (choice.StartsWith("6."))
                {
                    DisplayMoodBarChart();
                }
                else if (choice.StartsWith("7."))
                {
                    ShowPrivacyNotice();
                }
                else if (choice.StartsWith("8."))
                {
                    DrawHeader("🌻 Post a Coping Tip");
                    string tip = PromptText("✍️ Write a calming or self-care tip:");
                    if (string.IsNullOrWhiteSpace(tip)) continue;

                    communityTips.Add(new CopingTip(CurrentSessionUser.Username, tip, isLockedArchive: false));
                    SaveData();
                    WriteCenteredMarkup("[bold green]🌻 Tip posted![/]");
                    Pause();
                }
                else if (choice.StartsWith("9."))
                {
                    SubmitUserFeedback();
                }
            }
        }

        private static void ManageUsersAsAdmin()
        {
            while (true)
            {
                DrawHeader($"🛠️ Manage Users ({systemUsers.Count} Accounts)", () =>
                {
                    var table = new Table()
                        .Border(TableBorder.Rounded)
                        .BorderColor(Color.Yellow);

                    table.AddColumn("[bold cyan]#[/]");
                    table.AddColumn("[bold cyan]👤 Username[/]");
                    table.AddColumn("[bold cyan]🏷️ Role[/]");
                    table.AddColumn("[bold cyan]📊 Logs[/]");
                    table.AddColumn("[bold cyan]✅ Status[/]");
                    table.AddColumn("[bold cyan]🔒 Lock[/]");

                    for (int i = 0; i < systemUsers.Count; i++)
                    {
                        var u = systemUsers[i];
                        int logCount = moodHistory.Count(m => m.Username.Equals(u.Username, StringComparison.OrdinalIgnoreCase));
                        string status = u.IsApproved ? "[green]✅ Approved[/]" : "[yellow]⏳ Pending[/]";
                        string archiveStatus = u.IsProtected ? "[red]🔒 LOCKED[/]" : "[green]✏️ EDITABLE[/]";
                        table.AddRow(
                            (i + 1).ToString(),
                            Markup.Escape(u.Username),
                            Markup.Escape(u.Role),
                            $"[cyan]{logCount} logs[/]",
                            status,
                            archiveStatus
                        );
                    }
                    AnsiConsole.Write(Align.Center(table));
                    AnsiConsole.WriteLine();
                });

                string action = PromptChoice("🛠️ Pick an action:", new[]
                {
                    "🩺 Approve / Reject Pending Professionals",
                    IsProgDev() ? "🔑 Reset Password (ProgDev Full Access)" : "🔑 Reset Password (Editable Accounts Only)",
                    IsProgDev() ? "🗑️ Delete Account (ProgDev Full Access)" : "🗑️ Delete Account (Editable Accounts Only)",
                    "🔙 Back to Dashboard"
                });

                if (action.Contains("Back to Dashboard")) break;

                if (action.Contains("Approve / Reject"))
                {
                    var pending = systemUsers.Where(u => !u.IsApproved).ToList();
                    if (pending.Count == 0)
                    {
                        WriteCenteredMarkup("[green]✅ No pending accounts.[/]");
                        Pause();
                        continue;
                    }

                    var options = pending.Select(u => $"{u.Username} ({u.Role}) {(u.IsProtected ? "[🔒 LOCKED]" : "[✨ EDITABLE]")}").ToList();
                    options.Add("🔙 Back");

                    string selected = PromptChoice("⏳ Pick a pending account:", options);
                    if (selected.Contains("Back")) continue;

                    User targetUser = pending[options.IndexOf(selected)];
                    if (targetUser.IsProtected && !IsProgDev())
                    {
                        WriteCenteredMarkup($"[bold red]🔒 '{Markup.Escape(targetUser.Username)}' is a locked 3-year account and cannot be changed.[/]");
                        Pause();
                        continue;
                    }

                    string decision = PromptChoice($"⚖️ Action for {targetUser.Username}:", new[]
                    {
                        "✅ Approve",
                        "❌ Reject & Delete",
                        "🔙 Back"
                    });

                    if (decision.Contains("Approve"))
                    {
                        targetUser.IsApproved = true;
                        SaveData();
                        WriteCenteredMarkup($"[bold green]🎉 {Markup.Escape(targetUser.Username)} approved![/]");
                        Pause();
                    }
                    else if (decision.Contains("Reject"))
                    {
                        systemUsers.Remove(targetUser);
                        SaveData();
                        WriteCenteredMarkup($"[bold red]❌ {Markup.Escape(targetUser.Username)} removed.[/]");
                        Pause();
                    }
                }
                else if (action.Contains("Reset Password"))
                {
                    var userChoices = systemUsers.Select(u => $"{u.Username} {(u.IsProtected ? "[🔒 LOCKED]" : "[✏️ EDITABLE]")}").ToList();
                    userChoices.Add("🔙 Back");

                    string selected = PromptChoice("🔑 Pick a user:", userChoices);
                    if (selected.Contains("Back")) continue;

                    User userObj = systemUsers[userChoices.IndexOf(selected)];
                    if (userObj.IsProtected && !IsProgDev())
                    {
                        WriteCenteredMarkup($"[bold red]🔒 '{Markup.Escape(userObj.Username)}' is a locked 3-year account and cannot be edited.[/]");
                        Pause();
                        continue;
                    }

                    string newPass = PromptText($"🔑 New password for {userObj.Username}:", isSecret: true);
                    if (string.IsNullOrWhiteSpace(newPass)) continue;

                    userObj.Password = newPass;
                    SaveData();
                    WriteCenteredMarkup("[bold green]✅ Password updated.[/]");
                    Pause();
                }
                else if (action.Contains("Delete Account"))
                {
                    var deletable = systemUsers
                        .Where(u => !u.Username.Equals(CurrentSessionUser.Username, StringComparison.OrdinalIgnoreCase))
                        .ToList();

                    var options = deletable.Select(u => $"{u.Username} {(u.IsProtected ? "[🔒 LOCKED]" : "[✏️ EDITABLE]")}").ToList();
                    options.Add("🔙 Back");

                    string selected = PromptChoice("🗑️ Pick an account to delete:", options);
                    if (selected.Contains("Back")) continue;

                    User targetUser = deletable[options.IndexOf(selected)];
                    if (targetUser.IsProtected && !IsProgDev())
                    {
                        WriteCenteredMarkup($"[bold red]🔒 '{Markup.Escape(targetUser.Username)}' is a locked 3-year account and cannot be deleted.[/]");
                        Pause();
                        continue;
                    }

                    string confirm = PromptChoice($"⚠️ Delete '{targetUser.Username}' permanently?", new[] { "🗑️ Yes, Delete", "🔙 Back" });
                    if (confirm.Contains("Yes, Delete"))
                    {
                        systemUsers.Remove(targetUser);
                        SaveData();
                        WriteCenteredMarkup($"[bold red]🗑️ '{Markup.Escape(targetUser.Username)}' deleted.[/]");
                        Pause();
                    }
                }
            }
        }

        private static void ManageFeedbackAsAdmin()
        {
            while (true)
            {
                DrawHeader("📬 User Feedback");
                if (feedbackList.Count == 0)
                {
                    WriteCenteredMarkup("[yellow]📭 No feedback yet.[/]");
                    Pause();
                    return;
                }

                var distinctSenders = feedbackList
                    .Select(f => f.Username)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                var userFilterOptions = new List<string> { "👥 All Users" };
                userFilterOptions.AddRange(distinctSenders);
                userFilterOptions.Add("🔙 Back to Dashboard");

                string selectedUser = PromptChoice("🔍 Pick a user:", userFilterOptions);
                if (selectedUser.Contains("Back to Dashboard")) return;

                while (true)
                {
                    var filteredFeedback = selectedUser.Contains("All Users")
                        ? feedbackList.ToList()
                        : feedbackList.Where(f => f.Username.Equals(selectedUser, StringComparison.OrdinalIgnoreCase)).ToList();

                    if (filteredFeedback.Count == 0)
                    {
                        DrawHeader($"📬 Feedback ({selectedUser})", () =>
                        {
                            WriteCenteredMarkup($"[yellow]📭 No feedback left for {Markup.Escape(selectedUser)}.[/]");
                        });
                        Pause();
                        break;
                    }

                    DrawHeader($"📬 Feedback ({selectedUser})", () =>
                    {
                        var table = new Table()
                            .Border(TableBorder.Rounded)
                            .BorderColor(Color.Cyan1)
                            .Title($"[bold cyan]📬 Feedback ({Markup.Escape(selectedUser)})[/]");

                        table.AddColumn("[bold yellow]#[/]");
                        table.AddColumn("[bold yellow]👤 User[/]");
                        table.AddColumn("[bold yellow]📅 Date[/]");
                        table.AddColumn("[bold yellow]🏷️ Topic[/]");
                        table.AddColumn("[bold yellow]💬 Message[/]");
                        table.AddColumn("[bold yellow]📌 Status[/]");
                        table.AddColumn("[bold yellow]🔒 Lock[/]");

                        for (int i = 0; i < filteredFeedback.Count; i++)
                        {
                            var f = filteredFeedback[i];
                            string statusColor = f.Status == "Resolved" ? "[green]✅ Done[/]" : "[yellow]⏳ Pending[/]";
                            string lockColor = f.IsLockedArchive ? "[red]🔒 LOCKED[/]" : "[green]✨ EDITABLE[/]";
                            table.AddRow(
                                (i + 1).ToString(),
                                Markup.Escape(f.Username),
                                Markup.Escape(f.DateSubmitted),
                                Markup.Escape(f.Category),
                                Markup.Escape(f.Message),
                                statusColor,
                                lockColor
                            );
                        }

                        AnsiConsole.Write(Align.Center(table));
                        AnsiConsole.WriteLine();
                    });

                    string action = PromptChoice("📬 Pick an action:", new[]
                    {
                        IsProgDev() ? "✅ Mark as Done (ProgDev Full Access)" : "✅ Mark as Done (Editable Only)",
                        IsProgDev() ? "🗑️ Delete Feedback (ProgDev Full Access)" : "🗑️ Delete Feedback (Editable Only)",
                        "🔄 Pick Another User",
                        "🔙 Back to Dashboard"
                    });

                    if (action.Contains("Pick Another User")) break;
                    if (action.Contains("Back to Dashboard")) return;

                    if (action.Contains("Mark as Done"))
                    {
                        var resolveMap = new Dictionary<string, UserFeedback>();
                        var resolveChoices = new List<string>();

                        for (int i = 0; i < filteredFeedback.Count; i++)
                        {
                            var f = filteredFeedback[i];
                            string tag = f.IsLockedArchive ? "[🔒 LOCKED]" : "[✨ EDITABLE]";
                            string shortMsg = f.Message.Length > 30 ? f.Message.Substring(0, 30) + "..." : f.Message;
                            string label = $"#{i + 1} {tag} [{f.Status}] {f.Username} ({f.DateSubmitted}): {shortMsg}";
                            resolveMap[label] = f;
                            resolveChoices.Add(label);
                        }
                        resolveChoices.Add("🔙 Back");

                        string picked = PromptChoice("✅ Pick feedback to mark done:", resolveChoices);
                        if (picked.Contains("Back")) continue;

                        if (resolveMap[picked].IsLockedArchive && !IsProgDev())
                        {
                            WriteCenteredMarkup("[bold red]🔒 Locked 3-year records cannot be changed.[/]");
                            Pause();
                            continue;
                        }

                        resolveMap[picked].Status = "Resolved";
                        SaveData();
                        WriteCenteredMarkup("[bold green]✅ Marked as done![/]");
                        Pause();
                    }
                    else if (action.Contains("Delete Feedback"))
                    {
                        var labels = new List<string>();
                        for (int i = 0; i < filteredFeedback.Count; i++)
                        {
                            var f = filteredFeedback[i];
                            string tag = f.IsLockedArchive ? "[🔒 LOCKED]" : "[✨ EDITABLE]";
                            string shortMsg = f.Message.Length > 30 ? f.Message.Substring(0, 30) + "..." : f.Message;
                            labels.Add($"#{i + 1} {tag} [{f.Status}] {f.Username} ({f.DateSubmitted}): {shortMsg}");
                        }

                        var chosenIndices = PromptMultiChoice("🗑️ Pick feedback to delete:", labels);
                        if (chosenIndices.Count == 0)
                        {
                            WriteCenteredMarkup("[yellow]⚠️ Nothing selected.[/]");
                            Pause();
                            continue;
                        }

                        var deletableEntries = chosenIndices
                            .Select(idx => filteredFeedback[idx])
                            .Where(f => !f.IsLockedArchive || IsProgDev())
                            .ToList();

                        int blockedCount = chosenIndices.Count - deletableEntries.Count;
                        if (deletableEntries.Count == 0)
                        {
                            WriteCenteredMarkup("[bold red]🔒 Selected items are locked 3-year records and cannot be deleted.[/]");
                            Pause();
                            continue;
                        }

                        string confirm = PromptChoice($"⚠️ Delete {deletableEntries.Count} item(s)? ({blockedCount} locked item(s) skipped)", new[]
                        {
                            "🗑️ Yes, Delete",
                            "❌ Cancel"
                        });

                        if (confirm.Contains("Yes, Delete"))
                        {
                            foreach (var entry in deletableEntries)
                            {
                                feedbackList.Remove(entry);
                            }
                            SaveData();
                            WriteCenteredMarkup($"[bold red]🗑️ Deleted {deletableEntries.Count} item(s).[/]");
                            Pause();
                        }
                    }
                }
            }
        }

        private static void RunAdminMenu()
        {
            while (true)
            {
                DrawHeader("🛠️ Admin Dashboard", RenderWellnessHUD);
                string archiveOption = isThreeYearArchiveLocked
                    ? "6. 🛡️ 3-Year Archive Control (Locked)"
                    : "6. 🔓 3-Year Archive Control (Unlocked)";

                string choice = PromptChoice("✨ Choose an option:", new[]
                {
                    "1. 👥 Manage Users",
                    "2. 📋 View 3-Year Mood Records",
                    "3. 📊 View Mood Chart (2024 - 2026)",
                    "4. 🕊️ Freedom Wall",
                    "5. 📬 User Feedback",
                    archiveOption,
                    "7. 🚪 Log Out"
                });

                if (choice.StartsWith("7.")) break;

                if (choice.StartsWith("1.")) ManageUsersAsAdmin();
                else if (choice.StartsWith("2.")) DisplayDataTable();
                else if (choice.StartsWith("3.")) DisplayMoodBarChart();
                else if (choice.StartsWith("4.")) RunFreedomWallModule();
                else if (choice.StartsWith("5.")) ManageFeedbackAsAdmin();
                else if (choice.StartsWith("6.")) ManageThreeYearArchiveControl();
            }
        }

        private static void Main(string[] args)
        {
            try { Console.OutputEncoding = System.Text.Encoding.UTF8; } catch { }

            try
            {
                LoadData();
                ShowWelcomeScreen();

                while (true)
                {
                    CurrentSessionUser = null;
                    DrawHeader("🌿 Login & Sign Up");

                    string startChoice = PromptChoice("✨ Welcome to Hinga:", new[]
                    {
                        "🔑 Log In",
                        "🌱 Create New Account",
                        "🚪 Exit"
                    });

                    if (startChoice.Contains("Exit")) break;

                    if (startChoice.Contains("Create New Account"))
                    {
                        string roleChoice = PromptChoice("🎭 Pick your role:", new[]
                        {
                            "🌱 Guest (Student / User)",
                            "🩺 Professional (Counselor / Doctor)",
                            "🔙 Back"
                        });

                        if (roleChoice.Contains("Back")) continue;

                        DrawHeader("🌱 Create Account");
                        string newUsername = PromptText("👤 Choose a username:");
                        if (string.IsNullOrWhiteSpace(newUsername)) continue;

                        newUsername = newUsername.Trim();
                        if (systemUsers.Any(u => u.Username.Equals(newUsername, StringComparison.OrdinalIgnoreCase)))
                        {
                            WriteCenteredMarkup("[bold red]⚠️ That username is already taken![/]");
                            Pause();
                            continue;
                        }

                        string newPassword = PromptText("🔑 Create a password:", isSecret: true);
                        if (string.IsNullOrWhiteSpace(newPassword)) continue;

                        if (roleChoice.Contains("Guest"))
                        {
                            systemUsers.Add(new GuestUser(newUsername, newPassword, true, isProtected: false));
                            SaveData();
                            WriteCenteredMarkup("[bold green]🎉 Account created! You can log in now.[/]");
                        }
                        else
                        {
                            systemUsers.Add(new ProfessionalUser(newUsername, newPassword, false, isProtected: false));
                            SaveData();
                            WriteCenteredMarkup("[bold yellow]⏳ Account created! Please wait for Admin approval.[/]");
                        }
                        Pause();
                        continue;
                    }

                    DrawHeader("🔑 Log In");
                    string username = PromptText("👤 Username:");
                    if (string.IsNullOrWhiteSpace(username)) continue;

                    string password = PromptText("🔒 Password:", isSecret: true);
                    if (string.IsNullOrWhiteSpace(password)) continue;

                    CurrentSessionUser = systemUsers.FirstOrDefault(u =>
                        u.Username.Equals(username.Trim(), StringComparison.OrdinalIgnoreCase) && u.Password == password);

                    if (CurrentSessionUser == null)
                    {
                        WriteCenteredMarkup("[bold red]❌ Wrong username or password.[/]");
                        Pause();
                        continue;
                    }

                    if (!CurrentSessionUser.IsApproved)
                    {
                        WriteCenteredMarkup("[bold red]⏳ Your Professional account is still waiting for Admin approval.[/]");
                        CurrentSessionUser = null;
                        Pause();
                        continue;
                    }

                    if (CurrentSessionUser is GuestUser) RunGuestMenu();
                    else if (CurrentSessionUser is ProfessionalUser) RunProfessionalMenu();
                    else if (CurrentSessionUser is AdminUser) RunAdminMenu();
                }
            }
            finally
            {
                try { Console.CursorVisible = true; } catch { }
                foreach (var kvp in activeFileLocks)
                {
                    try { kvp.Value.Dispose(); } catch { }
                }
                activeFileLocks.Clear();
            }
        }
    }
}