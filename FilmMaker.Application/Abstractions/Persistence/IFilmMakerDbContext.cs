using FilmMaker.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FilmMaker.Application.Abstractions.Persistence
{
    public interface IFilmMakerDbContext 
    {
        DbSet<AdminProfile> AdminProfiles { get; }

         DbSet<BookingRequest> BookingRequests { get; }

         DbSet<CancellationRequest> CancellationRequests { get; }

         DbSet<City> Cities { get; }

         DbSet<ContractApproval> ContractApprovals { get; }

         DbSet<Conversation> Conversations { get; }

         DbSet<ConversationParticipant> ConversationParticipants { get; }

         DbSet<Country> Countries { get; }

         DbSet<DigitalContract> DigitalContracts { get; }

         DbSet<EscrowTransaction> EscrowTransactions { get; }

         DbSet<Itinerary> Itineraries { get; }

         DbSet<ItineraryCrewMember> ItineraryCrewMembers { get; }

         DbSet<ItineraryDriver> ItineraryDrivers { get; }

         DbSet<ItineraryStop> ItineraryStops { get; }

         DbSet<ItineraryVehicle> ItineraryVehicles { get; }

         DbSet<JobTitle> JobTitles { get; }

         DbSet<Location> Locations { get; }

         DbSet<LocationManagementAssignment> LocationManagementAssignments { get; }

         DbSet<LocationManagerCity> LocationManagerCities { get; }

         DbSet<LocationManagerProfile> LocationManagerProfiles { get; }

         DbSet<LocationManagerProject> LocationManagerProjects { get; }

         DbSet<LocationMedium> LocationMedia { get; }

         DbSet<LocationOwnerProfile> LocationOwnerProfiles { get; }

         DbSet<LocationType> LocationTypes { get; }

         DbSet<Message> Messages { get; }

         DbSet<ModerationAction> ModerationActions { get; }

         DbSet<Notification> Notifications { get; }

         DbSet<Payment> Payments { get; }

         DbSet<ProductionCompanyProfile> ProductionCompanyProfiles { get; }

         DbSet<Project> Projects { get; }

         DbSet<ProjectLocationManagerAssignment> ProjectLocationManagerAssignments { get; }

         DbSet<ProjectType> ProjectTypes { get; }

         DbSet<Service> Services { get; }

         DbSet<ServiceBooking> ServiceBookings { get; }

         DbSet<ServiceImage> ServiceImages { get; }

         DbSet<ServiceProviderCity> ServiceProviderCities { get; }

         DbSet<ServiceProviderProfile> ServiceProviderProfiles { get; }

         DbSet<ServiceProviderRequest> ServiceProviderRequests { get; }

         DbSet<ServiceRequest> ServiceRequests { get; }

         DbSet<ServiceType> ServiceTypes { get; }

         DbSet<User> Users { get; }

         DbSet<VerificationRequest> VerificationRequests { get; }

         DbSet<VisitRequest> VisitRequests { get; }

        DbSet<ProductionCompanyProductionType> ProductionCompanyProductionTypes { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
