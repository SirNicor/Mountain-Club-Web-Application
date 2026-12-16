namespace Domain.Constants;

public static class RbacPages
{
    public const string Home = "home";
    public const string About = "about";
    public const string Auth = "auth";
    public const string Events = "events";
    public const string EventDetail = "event_detail";
    public const string EventCreate = "event_create";
    public const string EventEdit = "event_edit";
    public const string Registration = "registration";
    public const string MyEvents = "my_events";
    public const string Profile = "profile";
    public const string Articles = "articles";
    public const string ArticleDetail = "article_detail";
    public const string ArticleCreate = "article_create";
    public const string ArticleEdit = "article_edit";
    public const string Albums = "albums";
    public const string AlbumDetail = "album_detail";
    public const string AlbumCreate = "album_create";
    public const string AdminPanel = "admin_panel";
    public const string AdminUsers = "admin_users";
    public const string AdminApprovals = "admin_approvals";
    public const string AdminEvents = "admin_events";
    public const string AdminArticles = "admin_articles";
    public const string AdminAlbums = "admin_albums";
    public const string AdminLookups = "admin_lookups";
    public const string AdminAudit = "admin_audit";
    public const string Notifications = "notifications";
}

public static class RbacActivities
{
    public const string View = "view";
    public const string List = "list";
    public const string Create = "create";
    public const string Update = "update";
    public const string Patch = "patch";
    public const string Delete = "delete";
    public const string Confirm = "confirm";
    public const string Cancel = "cancel";
    public const string Approve = "approve";
    public const string Reject = "reject";
    public const string Manage = "manage";
    public const string Publish = "publish";
    public const string Upload = "upload";
    public const string MarkAttendance = "mark_attendance";
}

public static class RbacRoles
{
    public const string Admin = "Admin";
    public const string Instructor = "Instructor";
    public const string Member = "Member";
    public const string Guest = "Guest";
    public const string Copywriter = "Copywriter";
    public const string Coach = "Coach";
}