using System;
using System.Collections.Generic;
using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.Infrastructure.Persistence;

public partial class FilmMakerDbContext : DbContext, IFilmMakerDbContext
{
    public FilmMakerDbContext()
    {
    }

    public FilmMakerDbContext(DbContextOptions<FilmMakerDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AdminProfile> AdminProfiles { get; set; }

    public virtual DbSet<BookingRequest> BookingRequests { get; set; }

    public virtual DbSet<CancellationRequest> CancellationRequests { get; set; }

    public virtual DbSet<City> Cities { get; set; }

    public virtual DbSet<ContractApproval> ContractApprovals { get; set; }

    public virtual DbSet<Conversation> Conversations { get; set; }

    public virtual DbSet<ConversationParticipant> ConversationParticipants { get; set; }

    public virtual DbSet<Country> Countries { get; set; }

    public virtual DbSet<DigitalContract> DigitalContracts { get; set; }

    public virtual DbSet<EscrowTransaction> EscrowTransactions { get; set; }

    public virtual DbSet<Itinerary> Itineraries { get; set; }

    public virtual DbSet<ItineraryCrewMember> ItineraryCrewMembers { get; set; }

    public virtual DbSet<ItineraryDriver> ItineraryDrivers { get; set; }

    public virtual DbSet<ItineraryStop> ItineraryStops { get; set; }

    public virtual DbSet<ItineraryVehicle> ItineraryVehicles { get; set; }

    public virtual DbSet<JobTitle> JobTitles { get; set; }

    public virtual DbSet<Location> Locations { get; set; }

    public virtual DbSet<LocationManagementAssignment> LocationManagementAssignments { get; set; }

    public virtual DbSet<LocationManagerCity> LocationManagerCities { get; set; }

    public virtual DbSet<LocationManagerProfile> LocationManagerProfiles { get; set; }

    public virtual DbSet<LocationManagerProject> LocationManagerProjects { get; set; }

    public virtual DbSet<LocationMedium> LocationMedia { get; set; }

    public virtual DbSet<LocationOwnerProfile> LocationOwnerProfiles { get; set; }

    public virtual DbSet<LocationType> LocationTypes { get; set; }

    public virtual DbSet<Message> Messages { get; set; }

    public virtual DbSet<ModerationAction> ModerationActions { get; set; }

    public virtual DbSet<Notification> Notifications { get; set; }

    public virtual DbSet<Payment> Payments { get; set; }

    public virtual DbSet<ProductionCompanyProfile> ProductionCompanyProfiles { get; set; }

    public virtual DbSet<Project> Projects { get; set; }

    public virtual DbSet<ProjectLocationManagerAssignment> ProjectLocationManagerAssignments { get; set; }

    public virtual DbSet<ProjectType> ProjectTypes { get; set; }

    public virtual DbSet<Service> Services { get; set; }

    public virtual DbSet<ServiceBooking> ServiceBookings { get; set; }

    public virtual DbSet<ServiceImage> ServiceImages { get; set; }

    public virtual DbSet<ServiceProviderCity> ServiceProviderCities { get; set; }

    public virtual DbSet<ServiceProviderProfile> ServiceProviderProfiles { get; set; }

    public virtual DbSet<ServiceProviderRequest> ServiceProviderRequests { get; set; }

    public virtual DbSet<ServiceRequest> ServiceRequests { get; set; }

    public virtual DbSet<ServiceType> ServiceTypes { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<VerificationRequest> VerificationRequests { get; set; }

    public virtual DbSet<VisitRequest> VisitRequests { get; set; }

    public virtual DbSet<ProductionCompanyProductionType> ProductionCompanyProductionTypes { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FilmMakerDbContext).Assembly);

        OnModelCreatingPartial(modelBuilder);

        base.OnModelCreating(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
