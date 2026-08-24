# API Building Workflow

This document defines the official order for building Film Maker APIs.

Any AI or developer must follow this workflow step by step before generating or implementing any API.

## Source Of Truth Priority

Always build APIs according to this priority:

1. `Film Maker DB Analysis.pdf`
2. `README.md`
3. SQL Server scripts in the `README` folder
4. General .NET / SQL Server best practices

If a requirement is not defined in the project documents, say:

`This requirement is not specified in the project documentation.`

Do not invent new modules, tables, statuses, workflows, roles, permissions, or APIs unless explicitly requested.

## API Building Strategy

Build APIs by business workflow, not by database entity.

The system is role-based and process-based. Many tables are not standalone CRUD resources. For example:

- `BookingRequests` depends on Production Company, Project, Location, requested user, recipient user, and optionally an accepted Project Location Manager Assignment.
- `ServiceRequests` may be created by a Production Company or by an assigned Location Manager acting on behalf of the Production Company.
- `Itineraries` belong to the Location Manager workflow and should not be treated as a generic top-level module.
- `DigitalContracts`, `Payments`, and `EscrowTransactions` depend on accepted booking flows and financial business rules.

Therefore, APIs must be implemented module by module according to business flows.

## Mandatory API Design Rules

For every API group:

1. Confirm the actor allowed to use the API.
2. Confirm the business process from the PDF.
3. Confirm the physical tables and foreign keys from SQL.
4. Confirm required statuses.
5. Confirm authorization rules.
6. Confirm validation rules.
7. Confirm whether the record should be soft deleted, archived, or status changed.
8. Confirm if the operation is direct CRUD or part of a workflow.
9. Do not expose APIs that contradict ownership rules.
10. Do not let nullable database fields become unclear business rules.
11. Controller Responsibility Rules
## Recommended Implementation Order

### Phase 1: Foundation Lookup APIs

Build lookup APIs first because other modules depend on them.

Tables:

- `Countries`
- `Cities`
- `LocationTypes`
- `ServiceTypes`
- `ProjectTypes`
- `JobTitles`

Required API groups:

- Country management
- City management
- Location type management
- Service type management
- Project type management
- Job title management

Main actors:

- Admin for create, update, delete
- All relevant roles for read/list operations where required by the PDF

Notes:

- `Cities` belongs to `Countries`.
- Lookup delete should be handled carefully because lookups may be referenced by business records.
- Prefer soft delete or deactivate through `IsActive` unless a hard delete is explicitly safe.

### Phase 2: Identity, Roles, Profiles, And Verification

Build authentication and role profile APIs before business workflows.

Tables:

- `Users`
- `AdminProfiles`
- `LocationManagerProfiles`
- `LocationOwnerProfiles`
- `ProductionCompanyProfiles`
- `ServiceProviderProfiles`
- `LocationManagerCities`
- `ServiceProviderCities`
- `ProductionCompanyProductionTypes`
- `VerificationRequests`

Required API groups:

- Sign up
- Login
- OTP / verification flow if required by implementation
- Get current user profile
- Save profile details
- Update profile details
- Create Production Company profile with multiple production type selections
- Submit verification request
- Admin review verification request

Main actors:

- Admin
- Location Manager
- Location Owner
- Production Company
- Service Provider

Rules:

- `Users` stores common authentication fields.
- Each role-specific profile depends on one `User`.
- A user has one system role.
- Profile APIs must respect the user's role.
- Production Company profile creation uses multiple `ProductionTypeIds`, validates active `ProjectTypes`, prevents duplicates, and stores them through `ProductionCompanyProductionTypes`.
- `VerificationRequests.Status` values are `Pending`, `Approved`, `Rejected`.

### Phase 3: Location Owner Workflow

Build location owner APIs after identity and lookups.

Tables:

- `LocationOwnerProfiles`
- `Locations`
- `LocationMedia`
- `BookingRequests`
- `VisitRequests`
- `LocationManagementAssignments`
- `Notifications`

Required API groups:

- Count active locations by LocationOwnerId
- Count archived locations by LocationOwnerId
- Count pending booking requests by LocationOwnerId
- Count pending visit requests by LocationOwnerId
- Create location
- Update location
- Archive or deactivate location
- Get active locations by LocationOwnerId
- Get archived locations by LocationOwnerId
- Get booked, pending, and rejected locations
- Upload/manage location media
- View booking requests for owned locations
- Accept booking request
- Reject booking request
- View visit requests for owned locations
- Accept visit request
- Reject visit request
- View notifications

Rules:

- A `Location` belongs to one `LocationOwnerProfile`.
- `LocationMedia` cannot exist without a `Location`.
- Locations are archived instead of permanently deleted.
- Location Owner only approves or rejects requests related to locations they own.

### Phase 4: Production Company Workflow

Build Production Company APIs after locations exist.

Tables:

- `ProductionCompanyProfiles`
- `ProductionCompanyProductionTypes`
- `Projects`
- `ProjectLocationManagerAssignments`
- `Locations`
- `BookingRequests`
- `VisitRequests`
- `ServiceRequests`
- `Itineraries`
- `Notifications`

Required API groups:

- Create project
- Update project
- Delete or deactivate project
- View projects by ProductionCompanyId
- View project details
- Browse locations
- View location details
- Create booking request directly
- Create visit request directly
- View booking and visit request statuses
- View location managers
- Search and filter location managers
- Assign project to location manager
- View project assignments
- Cancel project assignment
- End active project assignment
- Reassign project to another location manager
- View service list
- Request service directly
- View notifications

Rules:

- A `Project` is owned by one `ProductionCompanyProfile`.
- Production Company owns and creates Projects.
- Production Company may have multiple production types through `ProductionCompanyProductionTypes`.
- Production Company may create booking, visit, and service requests directly.
- Production Company can assign a project to a Location Manager.
- The assigning Production Company must own the Project.
- Production Company should not create itineraries unless this conflict is explicitly resolved, because the PDF notes that itinerary creation belongs to Location Manager.

### Phase 5: Location Manager Project Assignment Workflow

Build this before Location Manager operational APIs.

Tables:

- `ProjectLocationManagerAssignments`
- `Projects`
- `LocationManagerProfiles`
- `ProductionCompanyProfiles`

Required API groups:

- View all project assignments by LocationManagerId
- View pending project assignments
- View accepted project assignments
- View rejected project assignments
- View project assignment details
- Accept project assignment
- Reject project assignment
- View assigned project details

Statuses:

- `Pending`
- `Accepted`
- `Rejected`
- `Cancelled`
- `Ended`

Rules:

- Only an accepted and active assignment authorizes the Location Manager to act on behalf of the Production Company.
- Assignment does not transfer project ownership.
- Location Manager does not own or create the assigned Project.

### Phase 6: Location Manager Operational Workflow

Build these APIs only after assignment authorization exists.

Tables:

- `Locations`
- `LocationManagementAssignments`
- `BookingRequests`
- `VisitRequests`
- `ServiceRequests`
- `ServiceProviderRequests`
- `Itineraries`
- `ItineraryStops`
- `ItineraryCrewMembers`
- `ItineraryDrivers`
- `ItineraryVehicles`
- `Notifications`

Required API groups:

- View Location Manager profile details
- Save Location Manager profile details
- Update Location Manager profile details
- View all active locations by LocationManagerId
- View all locations available to the Location Manager
- Browse all locations for assigned project
- Filter locations by city
- Filter locations by country
- Filter locations by location type
- Filter locations by daily price
- Filter locations by hourly price
- Filter locations by keyword
- Get locations by LocationManagerId
- View location details
- View location details by LocationId
- Create booking request for assigned project
- Create visit request for assigned project
- Create service request for assigned project
- View booking requests created for assigned project
- View visit requests created for assigned project
- View accepted visit requests sent by LocationManagerId
- View pending visit requests sent by LocationManagerId
- View rejected visit requests sent by LocationManagerId
- View service requests created for assigned project
- View all services
- View service details
- View service details by ServiceId
- View accepted services by LocationManagerId
- View pending services by LocationManagerId
- View rejected services by LocationManagerId
- Select service provider
- Send service provider request
- View service provider request status
- Create itinerary
- View itineraries by LocationManagerId
- View itinerary details
- Edit itinerary
- View itinerary map
- Export itinerary to PDF
- Soft delete itinerary
- Create and manage itinerary crew members
- Create and manage itinerary drivers
- Create and manage itinerary vehicles
- View notifications

Rules:

- Location Manager may act only through an accepted active `ProjectLocationManagerAssignment`.
- `ProjectAssignmentId` is required when Location Manager creates booking, visit, or service requests.
- `RequestedByUserId` must store the actual user who created the request.
- Itinerary belongs to the Location Manager context.
- Crew, drivers, vehicles, and stops belong inside the itinerary context and are not independent top-level modules.

### Phase 7: Location Management Assignment Workflow

Build this when Location Managers need permission to manage specific locations.

Tables:

- `LocationManagementAssignments`
- `LocationManagerProfiles`
- `Locations`
- `LocationOwnerProfiles`

Required API groups:

- Location Manager requests to manage a location
- Location Owner views pending management requests
- Location Owner approves management request
- Location Owner rejects management request
- Location Manager views accepted, pending, and rejected location management assignments

Statuses:

- `Pending`
- `Accepted`
- `Rejected`
- `Cancelled`

Rules:

- Only an accepted assignment allows the Location Manager to manage the Location.
- Approval must come from the owner of the Location.

### Phase 8: Service Provider Workflow

Build service provider APIs after service requests are defined.

Tables:

- `ServiceProviderProfiles`
- `Services`
- `ServiceImages`
- `ServiceRequests`
- `ServiceProviderRequests`
- `ServiceBookings`
- `Notifications`

Required API groups:

- View service provider dashboard counts
- View services by ServiceProviderId
- View service details
- Create service
- Update service
- Delete or deactivate service
- Manage service images
- View service provider requests
- Accept service provider request
- Reject service provider request
- View request initiator
- View related production company
- View related project
- View related location
- View notifications
- Update service provider details

Rules:

- A `ServiceProviderProfile` may offer multiple `Services`.
- `ServiceImages` cannot exist without a `Service`.
- A `ServiceProviderRequest` is created when a service request is sent to a selected provider.
- `ServiceBooking` is created only after a Service Provider accepts a `ServiceProviderRequest`.

### Phase 9: Booking, Contract, Payment, Escrow, And Cancellation Workflow

Build this after booking request acceptance is implemented.

Tables:

- `BookingRequests`
- `DigitalContracts`
- `ContractApprovals`
- `Payments`
- `EscrowTransactions`
- `CancellationRequests`

Required API groups:

- Generate digital contract after accepted booking
- View digital contract
- Approve contract
- Reject contract approval
- Create payment
- View payments
- Create escrow transaction
- Release escrow
- Refund escrow
- Request cancellation
- Process cancellation

Rules:

- A pending or rejected booking request does not have a contract.
- An accepted booking request may generate one digital contract.
- A digital contract may have one or more payments.
- A payment may have one escrow transaction.
- Historical financial records should not be cascade deleted.
- BookingRequest, DigitalContract, Payment, and ServiceBooking should use status changes or soft deletion instead of permanent deletion.

### Phase 10: Communication And Notification Workflow

Build shared communication APIs after core workflows exist.

Tables:

- `Conversations`
- `ConversationParticipants`
- `Messages`
- `Notifications`

Required API groups:

- Create conversation
- Add participants
- View conversations by user
- Send message
- View messages
- Mark message as read if required
- View notifications
- Mark notification as read

Rules:

- Users participate in conversations through `ConversationParticipants`.
- Messages cannot exist without a conversation.
- A conversation should have at least two participants according to the PDF.
- Notifications belong to one receiving user.

### Phase 11: Admin And Moderation Workflow

Build admin moderation after main business modules exist.

Tables:

- `AdminProfiles`
- `ModerationActions`
- Lookup tables
- `VerificationRequests`

Required API groups:

- Manage location types
- Manage countries
- Manage cities
- Manage service types
- Manage project types
- Manage job titles
- Review verification requests
- Create moderation action
- Enable, disable, hide, delete, or restore target entities where supported

Possible moderation targets:

- `Location`
- `Service`
- `LocationMedia`
- `ServiceImage`
- `User`

Possible moderation actions:

- `Disable`
- `Enable`
- `Hide`
- `Delete`
- `Restore`

Rules:

- Admin moderation must not bypass documented business ownership rules unless the PDF explicitly allows it.
- Moderation actions should be recorded in `ModerationActions`.

## Per-API Checklist

Before implementing any endpoint, answer these questions:

1. Which actor uses this endpoint?
2. Which PDF requirement defines it?
3. Which table or tables does it touch?
4. Which foreign keys must be validated?
5. Which status values are allowed?
6. Is this operation allowed directly, or only through an accepted assignment?
7. Who owns the target record?
8. Is `RequestedByUserId`, `RecipientUserId`, `CreatedBy`, or another audit field required?
9. Should this operation hard delete, soft delete, archive, deactivate, or change status?
10. What response should be returned?
11. What edge cases must be rejected?
12. What tests are needed?

## Required Validation Themes

Apply these validations consistently:

- Authenticated user must match the expected role.
- Owner IDs must match the logged-in user's profile.
- Referenced records must exist and be active.
- Accepted assignment must exist before delegated Location Manager operations.
- Date ranges must be valid where start and end dates exist.
- Status transitions must be controlled.
- Duplicate active assignments or duplicate pending requests should be prevented when business rules require it.
- Files and media must be tied to their parent entity.
- Financial records must not be physically deleted.

## Recommended API Implementation Pattern

For each phase:

1. Read the related PDF section.
2. Read the related SQL table definitions.
3. Define the API group name.
4. Define request DTOs.
5. Define response DTOs.
6. Implement commands and queries according to the existing project architecture.
7. Add authorization checks.
8. Add validation.
9. Add database operations through the existing EF Core context.
10. Add tests for success, authorization failure, validation failure, and missing record cases.
11. Update API documentation.

## Important Conflicts And Notes

- The PDF mentions Production Company `Create Itinerary`, but also includes a comment saying the Production Company should not create an itinerary and that this belongs to Location Manager only. Treat this as a conflict and do not silently implement Production Company itinerary creation.
- `Project` and `LocationManagerProject` are different entities. Do not merge them.
- `BookingRequest` and `VisitRequest` are separate business processes. Do not combine them.
- `ServiceRequest`, `ServiceProviderRequest`, and `ServiceBooking` are different steps. Do not collapse them into one table or one generic API.
- `ProjectAssignmentId` is required for Location Manager delegated operations, but nullable when Production Company creates the request directly.
- `RequestedByUserId` identifies the actual user who created the request.

## Final Rule

Build the API surface from business workflows first, then map each workflow to entities and SQL tables.

Never build generic CRUD endpoints first if the PDF defines a specific role-based business process.
