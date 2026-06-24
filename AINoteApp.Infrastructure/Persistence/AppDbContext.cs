using AINoteApp.Domain.Entities;
using AINoteApp.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using NotebookEntity = AINoteApp.Domain.Entities.Notebook;

namespace AINoteApp.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Note> Notes => Set<Note>();
    public DbSet<Folder> Folders => Set<Folder>();
    public DbSet<Tag> Tags => Set<Tag>();
    public DbSet<NoteTag> NoteTags => Set<NoteTag>();
    public DbSet<Subscription> Subscriptions => Set<Subscription>();
    public DbSet<AiLog> AiLogs => Set<AiLog>();
    public DbSet<Attachment> Attachments => Set<Attachment>();
    public DbSet<Comment> Comments => Set<Comment>();
    public DbSet<Mindmap> Mindmaps => Set<Mindmap>();
    public DbSet<Workspace> Workspaces => Set<Workspace>();
    public DbSet<WorkspaceMember> WorkspaceMembers => Set<WorkspaceMember>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<UserPermission> UserPermissions => Set<UserPermission>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<NotebookEntity> Notebooks => Set<NotebookEntity>();
    public DbSet<Source> Sources => Set<Source>();
    public DbSet<SourceChunk> SourceChunks => Set<SourceChunk>();
    public DbSet<ChatSession> ChatSessions => Set<ChatSession>();
    public DbSet<ChatMessage> ChatMessages => Set<ChatMessage>();
    public DbSet<Citation> Citations => Set<Citation>();
    public DbSet<Embedding> Embeddings => Set<Embedding>();
    public DbSet<Flashcard> Flashcards => Set<Flashcard>();
    public DbSet<StudyGuide> StudyGuides => Set<StudyGuide>();
    public DbSet<PodcastScript> PodcastScripts => Set<PodcastScript>();
    public DbSet<Timeline> Timelines => Set<Timeline>();
    public DbSet<AIConversation> AIConversations => Set<AIConversation>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        modelBuilder.Entity<NoteTag>().HasKey(nt => new { nt.NoteId, nt.TagId });
        modelBuilder.Entity<WorkspaceMember>().HasKey(wm => new { wm.WorkspaceId, wm.UserId });

        modelBuilder.Entity<User>().HasIndex(x => x.Email).IsUnique();
        modelBuilder.Entity<Role>().HasIndex(x => x.Name).IsUnique();
        modelBuilder.Entity<Permission>().HasIndex(x => x.Name).IsUnique();
        modelBuilder.Entity<RolePermission>().HasIndex(x => new { x.RoleId, x.PermissionId }).IsUnique();
        modelBuilder.Entity<UserPermission>().HasIndex(x => new { x.UserId, x.PermissionId }).IsUnique();
        modelBuilder.Entity<RefreshToken>().HasIndex(x => x.TokenHash).IsUnique();
        modelBuilder.Entity<SourceChunk>().HasIndex(x => new { x.SourceId, x.Index }).IsUnique();
        modelBuilder.Entity<Embedding>().HasIndex(x => x.SourceChunkId).IsUnique();

        modelBuilder.Entity<Source>().Property(s => s.Content).HasColumnType("nvarchar(max)");
        modelBuilder.Entity<SourceChunk>().Property(s => s.Content).HasColumnType("nvarchar(max)");
        modelBuilder.Entity<ChatMessage>().Property(c => c.Content).HasColumnType("nvarchar(max)");
        modelBuilder.Entity<Embedding>().Property(e => e.Text).HasColumnType("nvarchar(max)");
        modelBuilder.Entity<Embedding>().Property(e => e.VectorJson).HasColumnType("nvarchar(max)");
        modelBuilder.Entity<StudyGuide>().Property(s => s.Content).HasColumnType("nvarchar(max)");
        modelBuilder.Entity<PodcastScript>().Property(p => p.Script).HasColumnType("nvarchar(max)");
        modelBuilder.Entity<Timeline>().Property(t => t.EventsJson).HasColumnType("nvarchar(max)");
        modelBuilder.Entity<AIConversation>().Property(a => a.Prompt).HasColumnType("nvarchar(max)");
        modelBuilder.Entity<AIConversation>().Property(a => a.Response).HasColumnType("nvarchar(max)");

        modelBuilder.Entity<NoteTag>()
            .HasOne(nt => nt.Note)
            .WithMany(n => n.NoteTags)
            .HasForeignKey(nt => nt.NoteId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<NoteTag>()
            .HasOne(nt => nt.Tag)
            .WithMany(t => t.NoteTags)
            .HasForeignKey(nt => nt.TagId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<WorkspaceMember>()
            .HasOne(wm => wm.User)
            .WithMany(u => u.WorkspaceMemberships)
            .HasForeignKey(wm => wm.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<WorkspaceMember>()
            .HasOne(wm => wm.Workspace)
            .WithMany(w => w.Members)
            .HasForeignKey(wm => wm.WorkspaceId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Comment>()
            .HasOne(c => c.User)
            .WithMany(u => u.Comments)
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Comment>()
            .HasOne(c => c.Note)
            .WithMany(n => n.Comments)
            .HasForeignKey(c => c.NoteId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Mindmap>()
            .HasOne(m => m.User)
            .WithMany(u => u.Mindmaps)
            .HasForeignKey(m => m.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Mindmap>()
            .HasOne(m => m.Note)
            .WithMany()
            .HasForeignKey(m => m.NoteId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<AiLog>()
            .HasOne(a => a.User)
            .WithMany(u => u.AiLogs)
            .HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<AiLog>()
            .HasOne(a => a.Note)
            .WithMany()
            .HasForeignKey(a => a.NoteId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Attachment>()
            .HasOne(a => a.Note)
            .WithMany(n => n.Attachments)
            .HasForeignKey(a => a.NoteId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<AuditLog>()
            .HasOne(a => a.User)
            .WithMany(u => u.AuditLogs)
            .HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Notification>()
            .HasOne(n => n.User)
            .WithMany(u => u.Notifications)
            .HasForeignKey(n => n.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Subscription>()
            .HasOne(s => s.User)
            .WithMany(u => u.Subscriptions)
            .HasForeignKey(s => s.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Tag>()
            .HasOne(t => t.User)
            .WithMany(u => u.Tags)
            .HasForeignKey(t => t.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Workspace>()
            .HasOne(w => w.Owner)
            .WithMany(u => u.OwnedWorkspaces)
            .HasForeignKey(w => w.OwnerId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Note>()
            .HasOne(n => n.User)
            .WithMany(u => u.Notes)
            .HasForeignKey(n => n.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Note>()
            .HasOne(n => n.Folder)
            .WithMany(f => f.Notes)
            .HasForeignKey(n => n.FolderId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Folder>()
            .HasOne(f => f.User)
            .WithMany(u => u.Folders)
            .HasForeignKey(f => f.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Folder>()
            .HasOne(f => f.Parent)
            .WithMany(f => f.Children)
            .HasForeignKey(f => f.ParentId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<User>()
            .HasOne(u => u.AssignedRole)
            .WithMany()
            .HasForeignKey(u => u.RoleId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<RolePermission>()
            .HasOne(rp => rp.Role)
            .WithMany(r => r.RolePermissions)
            .HasForeignKey(rp => rp.RoleId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<RolePermission>()
            .HasOne(rp => rp.Permission)
            .WithMany(p => p.RolePermissions)
            .HasForeignKey(rp => rp.PermissionId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<UserPermission>()
            .HasOne(up => up.User)
            .WithMany(u => u.UserPermissions)
            .HasForeignKey(up => up.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<UserPermission>()
            .HasOne(up => up.Permission)
            .WithMany(p => p.UserPermissions)
            .HasForeignKey(up => up.PermissionId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<RefreshToken>()
            .HasOne(rt => rt.User)
            .WithMany(u => u.RefreshTokens)
            .HasForeignKey(rt => rt.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<NotebookEntity>()
            .HasOne(n => n.Owner)
            .WithMany(u => u.Notebooks)
            .HasForeignKey(n => n.OwnerId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Source>()
            .HasOne(s => s.Notebook)
            .WithMany(n => n.Sources)
            .HasForeignKey(s => s.NotebookId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<SourceChunk>()
            .HasOne(c => c.Source)
            .WithMany(s => s.Chunks)
            .HasForeignKey(c => c.SourceId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<ChatSession>()
            .HasOne(c => c.Notebook)
            .WithMany(n => n.ChatSessions)
            .HasForeignKey(c => c.NotebookId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<ChatSession>()
            .HasOne(c => c.User)
            .WithMany(u => u.ChatSessions)
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<ChatMessage>()
            .HasOne(c => c.ChatSession)
            .WithMany(s => s.Messages)
            .HasForeignKey(c => c.ChatSessionId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Citation>()
            .HasOne(c => c.ChatMessage)
            .WithMany(m => m.Citations)
            .HasForeignKey(c => c.ChatMessageId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Citation>()
            .HasOne(c => c.Source)
            .WithMany()
            .HasForeignKey(c => c.SourceId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Citation>()
            .HasOne(c => c.SourceChunk)
            .WithMany()
            .HasForeignKey(c => c.SourceChunkId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Embedding>()
            .HasOne(e => e.Source)
            .WithMany(s => s.Embeddings)
            .HasForeignKey(e => e.SourceId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Embedding>()
            .HasOne(e => e.SourceChunk)
            .WithOne(c => c.Embedding)
            .HasForeignKey<Embedding>(e => e.SourceChunkId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Flashcard>()
            .HasOne(f => f.Notebook)
            .WithMany(n => n.Flashcards)
            .HasForeignKey(f => f.NotebookId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Flashcard>()
            .HasOne(f => f.Source)
            .WithMany()
            .HasForeignKey(f => f.SourceId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<StudyGuide>()
            .HasOne(s => s.Notebook)
            .WithMany(n => n.StudyGuides)
            .HasForeignKey(s => s.NotebookId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<PodcastScript>()
            .HasOne(p => p.Notebook)
            .WithMany(n => n.PodcastScripts)
            .HasForeignKey(p => p.NotebookId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Timeline>()
            .HasOne(t => t.Notebook)
            .WithMany(n => n.Timelines)
            .HasForeignKey(t => t.NotebookId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<AIConversation>()
            .HasOne(a => a.Notebook)
            .WithMany(n => n.AIConversations)
            .HasForeignKey(a => a.NotebookId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<AIConversation>()
            .HasOne(a => a.User)
            .WithMany(u => u.AIConversations)
            .HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<User>().HasQueryFilter(u => !u.IsDeleted);
        modelBuilder.Entity<Note>().HasQueryFilter(n => !n.IsDeleted);
        modelBuilder.Entity<Folder>().HasQueryFilter(f => !f.IsDeleted);
        modelBuilder.Entity<Role>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<Permission>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<RolePermission>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<UserPermission>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<RefreshToken>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<NotebookEntity>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<Source>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<SourceChunk>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<ChatSession>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<ChatMessage>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<Citation>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<Embedding>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<Flashcard>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<StudyGuide>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<PodcastScript>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<Timeline>().HasQueryFilter(x => !x.IsDeleted);
        modelBuilder.Entity<AIConversation>().HasQueryFilter(x => !x.IsDeleted);

        SeedDefaultSecurityData(modelBuilder);
    }

    private static void SeedDefaultSecurityData(ModelBuilder modelBuilder)
    {
        var createdAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var superAdminRoleId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var adminRoleId = Guid.Parse("22222222-2222-2222-2222-222222222222");
        var userRoleId = Guid.Parse("33333333-3333-3333-3333-333333333333");
        var passwordHash = "$2a$11$/OxyGOawBxyqDzHOtVZkTO2N8C9mO7CQr83BQLsuP2xB6m/IwSHfe";

        static Guid PermissionId(int index) => Guid.Parse($"aaaaaaaa-{index:0000}-0000-0000-{index:000000000000}");
        static Guid RolePermissionId(int index) => Guid.Parse($"bbbbbbbb-{index:0000}-0000-0000-{index:000000000000}");

        var permissions = new[]
        {
            (1, "admin.access", "admin", "access", "Access admin APIs"),
            (2, "users.read", "users", "read", "Read users"),
            (3, "users.create", "users", "create", "Create users"),
            (4, "users.update", "users", "update", "Update users"),
            (5, "users.delete", "users", "delete", "Delete and restore users"),
            (6, "users.manage_roles", "users", "manage_roles", "Manage user roles"),
            (7, "roles.read", "roles", "read", "Read roles"),
            (8, "roles.manage", "roles", "manage", "Manage roles"),
            (9, "permissions.read", "permissions", "read", "Read permissions"),
            (10, "permissions.manage", "permissions", "manage", "Manage permissions"),
            (11, "notebooks.read", "notebooks", "read", "Read notebooks"),
            (12, "notebooks.create", "notebooks", "create", "Create notebooks"),
            (13, "notebooks.update", "notebooks", "update", "Update notebooks"),
            (14, "notebooks.delete", "notebooks", "delete", "Delete notebooks"),
            (15, "sources.manage", "sources", "manage", "Manage notebook sources"),
            (16, "ai.use", "ai", "use", "Use AI features"),
            (17, "subscriptions.manage", "subscriptions", "manage", "Manage subscriptions"),
            (18, "auditlogs.read", "auditlogs", "read", "Read audit logs")
        };

        modelBuilder.Entity<Role>().HasData(
            new Role { Id = superAdminRoleId, Name = "SuperAdmin", Description = "Full system administration", IsSystem = true, CreatedAt = createdAt },
            new Role { Id = adminRoleId, Name = "Admin", Description = "Application administration", IsSystem = true, CreatedAt = createdAt },
            new Role { Id = userRoleId, Name = "User", Description = "Default authenticated user", IsSystem = true, CreatedAt = createdAt });

        modelBuilder.Entity<Permission>().HasData(permissions.Select(x => new Permission
        {
            Id = PermissionId(x.Item1),
            Name = x.Item2,
            Resource = x.Item3,
            Action = x.Item4,
            Description = x.Item5,
            CreatedAt = createdAt
        }));

        var rolePermissions = new List<RolePermission>();
        var rolePermissionIndex = 1;
        foreach (var permission in permissions)
        {
            rolePermissions.Add(new RolePermission
            {
                Id = RolePermissionId(rolePermissionIndex++),
                RoleId = superAdminRoleId,
                PermissionId = PermissionId(permission.Item1),
                CreatedAt = createdAt
            });
        }

        var adminPermissionIndexes = new[] { 1, 2, 3, 4, 5, 6, 7, 9, 11, 12, 13, 14, 15, 16, 17, 18 };
        foreach (var permissionIndex in adminPermissionIndexes)
        {
            rolePermissions.Add(new RolePermission
            {
                Id = RolePermissionId(rolePermissionIndex++),
                RoleId = adminRoleId,
                PermissionId = PermissionId(permissionIndex),
                CreatedAt = createdAt
            });
        }

        var userPermissionIndexes = new[] { 11, 12, 13, 14, 15, 16 };
        foreach (var permissionIndex in userPermissionIndexes)
        {
            rolePermissions.Add(new RolePermission
            {
                Id = RolePermissionId(rolePermissionIndex++),
                RoleId = userRoleId,
                PermissionId = PermissionId(permissionIndex),
                CreatedAt = createdAt
            });
        }

        modelBuilder.Entity<RolePermission>().HasData(rolePermissions);

        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = Guid.Parse("99999999-9999-9999-9999-999999999999"),
                Email = "superadmin@ainote.local",
                FullName = "AINote Super Admin",
                PasswordHash = passwordHash,
                Role = UserRole.SuperAdmin,
                RoleId = superAdminRoleId,
                PlanType = PlanType.ProTeam,
                IsActive = true,
                AiUsageToday = 0,
                AiUsageResetDate = createdAt.Date,
                CreatedAt = createdAt
            },
            new User
            {
                Id = Guid.Parse("88888888-8888-8888-8888-888888888888"),
                Email = "admin@ainote.local",
                FullName = "AINote Admin",
                PasswordHash = passwordHash,
                Role = UserRole.Admin,
                RoleId = adminRoleId,
                PlanType = PlanType.Premium,
                IsActive = true,
                AiUsageToday = 0,
                AiUsageResetDate = createdAt.Date,
                CreatedAt = createdAt
            },
            new User
            {
                Id = Guid.Parse("77777777-7777-7777-7777-777777777777"),
                Email = "user@ainote.local",
                FullName = "AINote User",
                PasswordHash = passwordHash,
                Role = UserRole.User,
                RoleId = userRoleId,
                PlanType = PlanType.Free,
                IsActive = true,
                AiUsageToday = 0,
                AiUsageResetDate = createdAt.Date,
                CreatedAt = createdAt
            });
    }
}
