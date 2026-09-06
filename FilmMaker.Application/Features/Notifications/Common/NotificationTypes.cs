namespace FilmMaker.Application.Features.Notifications.Common;

public static class NotificationTypes
{
    public const string BookingRequestCreated = "BookingRequestCreated";
    public const string BookingRequestAccepted = "BookingRequestAccepted";
    public const string BookingRequestRejected = "BookingRequestRejected";
    public const string BookingRequestCancelled = "BookingRequestCancelled";

    public const string VisitRequestCreated = "VisitRequestCreated";
    public const string VisitRequestAccepted = "VisitRequestAccepted";
    public const string VisitRequestRejected = "VisitRequestRejected";
    public const string VisitRequestCancelled = "VisitRequestCancelled";

    public const string ProjectAssignmentCreated = "ProjectAssignmentCreated";
    public const string ProjectAssignmentAccepted = "ProjectAssignmentAccepted";
    public const string ProjectAssignmentRejected = "ProjectAssignmentRejected";
    public const string ProjectAssignmentCancelled = "ProjectAssignmentCancelled";
    public const string ProjectAssignmentEnded = "ProjectAssignmentEnded";

    public const string ServiceProviderRequestCreated = "ServiceProviderRequestCreated";
    public const string ServiceProviderRequestAccepted = "ServiceProviderRequestAccepted";
    public const string ServiceProviderRequestRejected = "ServiceProviderRequestRejected";
    public const string ServiceProviderRequestCancelled = "ServiceProviderRequestCancelled";

    public const string LocationManagementRequestCreated = "LocationManagementRequestCreated";
    public const string LocationManagementRequestAccepted = "LocationManagementRequestAccepted";
    public const string LocationManagementRequestRejected = "LocationManagementRequestRejected";
    public const string LocationManagementRequestCancelled = "LocationManagementRequestCancelled";

    public const string NewMessage = "NewMessage";
}

public static class NotificationRelatedEntityTypes
{
    public const string BookingRequest = "BookingRequest";
    public const string VisitRequest = "VisitRequest";
    public const string ProjectAssignment = "ProjectAssignment";
    public const string ServiceProviderRequest = "ServiceProviderRequest";
    public const string LocationManagementAssignment = "LocationManagementAssignment";
    public const string Conversation = "Conversation";
}
