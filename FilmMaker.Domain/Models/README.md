# Domain Models

This folder contains the EF Core scaffolded domain model classes for the Film Maker database.

## Current Status

There are 44 model classes in this folder.

These models represent the database tables from the Film Maker SQL Server schema.

The model classes are declared as `partial`, which is useful because additional domain behavior can be added later in separate partial files without directly modifying scaffolded files.

## Model Style

The current models contain:

- Scalar properties mapped to table columns.
- Nullable CLR types for nullable database fields.
- Navigation properties for relationships.
- Collection navigation properties for one-to-many relationships.
- One-to-one navigation properties for user profiles.

The models currently do not contain business methods, domain events, or validation behavior.

## User And Profile Models

Models:

- `User`
- `AdminProfile`
- `LocationManagerProfile`
- `LocationOwnerProfile`
- `ProductionCompanyProfile`
- `ProductionCompanyProductionType`
- `ServiceProviderProfile`
- `VerificationRequest`

Purpose:

- `User` stores common account/authentication data: email, password, phone number, role, verification status, audit fields, and active state.
- Role-specific profile models store business attributes for each user role.
- `ProductionCompanyProductionType` stores the selected production/project types for a Production Company profile.
- `VerificationRequest` stores identity/IBAN document verification requests and optional admin review information.

Important relationships:

- `User` has optional one-to-one navigations to role profile models.
- `VerificationRequest` belongs to one `User`.
- `VerificationRequest` may be reviewed by an `AdminProfile`.

## Lookup And Reference Models

Models:

- `Country`
- `City`
- `LocationType`
- `ServiceType`
- `ProjectType`
- `JobTitle`

Purpose:

- Store shared lookup/reference data used by the system.

Important relationships:

- `Country` has many `Cities`.
- `City` is used by locations, production companies, Location Manager coverage, and Service Provider coverage.
- `LocationType` is used by locations.
- `ServiceType` is used by service provider profiles, services, and service requests.
- `ProjectType` is used by production companies and projects.
- `ProjectType` is connected to production companies through `ProductionCompanyProductionType` when a Production Company selects multiple production types.
- `JobTitle` is used by itinerary crew members.

## Location Models

Models:

- `Location`
- `LocationMedium`
- `LocationManagementAssignment`
- `LocationManagerCity`
- `LocationManagerProject`

Purpose:

- `Location` represents a filming location owned by a Location Owner.
- `LocationMedium` represents images/videos attached to a location.
- `LocationManagementAssignment` represents a Location Manager request/approval to manage a location.
- `LocationManagerCity` represents Location Manager city coverage.
- `LocationManagerProject` represents a Location Manager's previous professional project experience.

Important relationships:

- `Location` belongs to one `LocationOwnerProfile`.
- `Location` belongs to one `LocationType`.
- `Location` belongs to one `City`.
- `Location` has many `LocationMedia`.
- `LocationManagementAssignment` connects a `LocationManagerProfile` to a `Location`.
- `LocationManagerCity` connects a `LocationManagerProfile` to a `City`.

## Project And Assignment Models

Models:

- `Project`
- `ProjectLocationManagerAssignment`

Purpose:

- `Project` represents a project created and owned by a Production Company.
- `ProjectLocationManagerAssignment` represents assignment of a Production Company project to a Location Manager.

Important relationships:

- `Project` belongs to one `ProductionCompanyProfile`.
- `Project` belongs to one `ProjectType`.
- `ProjectLocationManagerAssignment` connects `Project`, `LocationManagerProfile`, and assigning `ProductionCompanyProfile`.

Important business meaning:

- Project ownership stays with the Production Company.
- Location Manager authority comes only from an accepted and active assignment.

## Booking, Visit, Contract, Payment, And Cancellation Models

Models:

- `BookingRequest`
- `VisitRequest`
- `DigitalContract`
- `ContractApproval`
- `Payment`
- `EscrowTransaction`
- `CancellationRequest`

Purpose:

- Represent location booking and visit workflows and their financial/contract follow-up records.

Important relationships:

- `BookingRequest` links `Project`, `ProductionCompanyProfile`, `Location`, requested user, recipient user, and optional project assignment.
- `VisitRequest` links the same main business parties as booking requests but represents a separate visit workflow.
- `DigitalContract` belongs to a `BookingRequest`.
- `ContractApproval` belongs to a `DigitalContract` and a `User`.
- `Payment` belongs to a `DigitalContract`.
- `EscrowTransaction` belongs to a `Payment` and a recipient `User`.
- `CancellationRequest` belongs to a `BookingRequest` and a requesting `User`.

Important business meaning:

- `BookingRequest` and `VisitRequest` are separate business processes.
- `ProjectAssignmentId` is nullable for direct Production Company operations and required by business rules when a Location Manager acts through an accepted assignment.
- `RequestedByUserId` stores the actual user who created the request.

## Service Marketplace Models

Models:

- `Service`
- `ServiceImage`
- `ServiceRequest`
- `ServiceProviderRequest`
- `ServiceBooking`
- `ServiceProviderCity`

Purpose:

- Represent service provider offerings and the workflow from service need to provider request to confirmed booking.

Important relationships:

- `Service` belongs to one `ServiceProviderProfile`.
- `Service` belongs to one `ServiceType`.
- `ServiceImage` belongs to one `Service`.
- `ServiceRequest` belongs to `Project`, `ProductionCompanyProfile`, `Location`, `ServiceType`, requested user, optional project assignment, and optional assigned Location Manager.
- `ServiceProviderRequest` connects a service request to a selected service provider and service.
- `ServiceBooking` connects the accepted service, provider, project, location, and service request.
- `ServiceProviderCity` connects a `ServiceProviderProfile` to a `City`.

Important business meaning:

- `ServiceRequest`, `ServiceProviderRequest`, and `ServiceBooking` are three different workflow steps.

## Itinerary Models

Models:

- `Itinerary`
- `ItineraryStop`
- `ItineraryCrewMember`
- `ItineraryDriver`
- `ItineraryVehicle`

Purpose:

- Represent Location Manager itinerary planning and the child records inside the itinerary context.

Important relationships:

- `Itinerary` belongs to one `LocationManagerProfile`.
- `Itinerary` may belong to one `Project`.
- `ItineraryStop` belongs to one `Itinerary` and may reference a registered `Location`.
- `ItineraryCrewMember` belongs to one `Itinerary` and one `JobTitle`.
- `ItineraryDriver` belongs to one `Itinerary`.
- `ItineraryVehicle` belongs to one `Itinerary` and may reference an itinerary driver.

Important business meaning:

- Crew members, drivers, vehicles, and stops are not standalone top-level modules.
- They belong inside the itinerary workflow.

## Communication And Admin Models

Models:

- `Conversation`
- `ConversationParticipant`
- `Message`
- `Notification`
- `ModerationAction`

Purpose:

- Represent user conversations, messages, notifications, and admin moderation.

Important relationships:

- `ConversationParticipant` connects `User` and `Conversation`.
- `Message` belongs to a `Conversation` and sender `User`.
- `Notification` belongs to one `User`.
- `ModerationAction` belongs to one `AdminProfile`.

## Rules For Future Work

- Do not recreate these models when building APIs.
- Reuse these models through `IFilmMakerDbContext`.
- Do not merge models that represent separate business workflows.
- Be careful when editing scaffolded models directly.
- Prefer adding separate partial classes if domain behavior needs to be added later.
