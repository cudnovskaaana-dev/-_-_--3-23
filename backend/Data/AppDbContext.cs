using backend.Models;
using Microsoft.EntityFrameworkCore;
namespace backend.Data;
public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<CableTicket> CableTickets => Set<CableTicket>();
    public DbSet<NetworkSite> NetworkSites => Set<NetworkSite>();
    public DbSet<AppUser> AppUsers => Set<AppUser>();
    public DbSet<TicketStatusHistory> TicketStatusHistory => Set<TicketStatusHistory>();
    protected override void OnModelCreating(ModelBuilder model)
    {
        var ticket = model.Entity<CableTicket>();
        ticket.ToTable("cable_tickets", table => { table.HasCheckConstraint("cable_tickets_status_check", "status IN ('New', 'InProgress', 'Closed', 'Cancelled')"); table.HasCheckConstraint("cable_tickets_title_length_check", "char_length(title) BETWEEN 5 AND 80"); table.HasCheckConstraint("cable_tickets_description_length_check", "char_length(description) BETWEEN 10 AND 500"); });
        ticket.HasIndex(x=>x.Status); ticket.HasIndex(x=>x.SiteId); ticket.HasIndex(x=>x.Number).IsUnique(); ticket.HasIndex(x=>x.AssigneeUserId);
        ticket.Property(x=>x.Id).HasColumnName("id"); ticket.Property(x=>x.Number).HasColumnName("number").HasColumnType("character varying(20)").HasComputedColumnSql("'КБ-' || (100 + id)::text", stored:true); ticket.Property(x=>x.Title).HasColumnName("title").HasMaxLength(80); ticket.Property(x=>x.Description).HasColumnName("description").HasMaxLength(500); ticket.Property(x=>x.Status).HasColumnName("status").HasMaxLength(20); ticket.Property(x=>x.SiteId).HasColumnName("site_id"); ticket.Property(x=>x.CreatedByUserId).HasColumnName("created_by_user_id"); ticket.Property(x=>x.AssigneeUserId).HasColumnName("assignee_user_id"); ticket.Property(x=>x.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
        ticket.HasOne<NetworkSite>().WithMany().HasForeignKey(x=>x.SiteId).OnDelete(DeleteBehavior.Restrict); ticket.HasOne<AppUser>().WithMany().HasForeignKey(x=>x.CreatedByUserId).OnDelete(DeleteBehavior.Restrict); ticket.HasOne<AppUser>().WithMany().HasForeignKey(x=>x.AssigneeUserId).OnDelete(DeleteBehavior.Restrict);
        var history = model.Entity<TicketStatusHistory>();
        history.ToTable("ticket_status_history", table =>
        {
            table.HasCheckConstraint("ticket_status_history_from_status_check", "from_status IS NULL OR from_status IN ('New', 'InProgress', 'Closed', 'Cancelled')");
            table.HasCheckConstraint("ticket_status_history_to_status_check", "to_status IN ('New', 'InProgress', 'Closed', 'Cancelled')");
        });
        history.Property(x => x.Id).HasColumnName("id");
        history.Property(x => x.TicketId).HasColumnName("ticket_id");
        history.Property(x => x.FromStatus).HasColumnName("from_status").HasMaxLength(20);
        history.Property(x => x.ToStatus).HasColumnName("to_status").HasMaxLength(20);
        history.Property(x => x.ChangedByUserId).HasColumnName("changed_by_user_id");
        history.Property(x => x.ChangedAt).HasColumnName("changed_at").HasDefaultValueSql("now()");
        history.HasIndex(x => new { x.TicketId, x.ChangedAt });
        history.HasOne(x => x.Ticket).WithMany(x => x.StatusHistory).HasForeignKey(x => x.TicketId).OnDelete(DeleteBehavior.Restrict);
        history.HasOne<AppUser>().WithMany().HasForeignKey(x => x.ChangedByUserId).OnDelete(DeleteBehavior.Restrict);
        var site=model.Entity<NetworkSite>(); site.ToTable("network_sites"); site.Property(x=>x.Id).HasColumnName("id"); site.Property(x=>x.Name).HasColumnName("name").HasMaxLength(120); site.HasIndex(x=>x.Name).IsUnique();
        var user=model.Entity<AppUser>(); user.ToTable("app_users",table=>table.HasCheckConstraint("app_users_role_check","role IN ('Dispatcher', 'Electrician')")); user.Property(x=>x.Id).HasColumnName("id"); user.Property(x=>x.Login).HasColumnName("login").HasMaxLength(80); user.Property(x=>x.Role).HasColumnName("role").HasMaxLength(20); user.Property(x=>x.PasswordHash).HasColumnName("password_hash").HasMaxLength(500).HasDefaultValue(""); user.HasIndex(x=>x.Login).IsUnique();
    }
}
