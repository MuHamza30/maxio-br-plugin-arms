using System;
using System.Text.Json.Serialization;
using MindbodyPublicApi.Core.Enum;

namespace MindbodyPublicApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AllowedPermission>))]
public sealed class AllowedPermission : OpenStringEnum<AllowedPermission>
{
    private AllowedPermission(string value) : base(value)
    {
    }

    public static readonly AllowedPermission ManageClassAndEventDescriptions = new("ManageClassAndEventDescriptions");

    public static readonly AllowedPermission ManageClassSchedules = new("ManageClassSchedules");

    public static readonly AllowedPermission ScheduleFreeClassesAndEvents = new("ScheduleFreeClassesAndEvents");

    public static readonly AllowedPermission ScheduleResourcesForClassesAndEvents = new(
        "ScheduleResourcesForClassesAndEvents");

    public static readonly AllowedPermission SubstituteClassAndEventTeachers = new("SubstituteClassAndEventTeachers");

    public static readonly AllowedPermission BulkEditClassSchedules = new("BulkEditClassSchedules");

    public static readonly AllowedPermission AddStaffMembers = new("AddStaffMembers");

    public static readonly AllowedPermission ManagePersonalInfoForStaff = new("ManagePersonalInfoForStaff");

    public static readonly AllowedPermission ManageStaffSettings = new("ManageStaffSettings");

    public static readonly AllowedPermission ManageStaffLogins = new("ManageStaffLogins");

    public static readonly AllowedPermission ManageStaffSchedules = new("ManageStaffSchedules");

    public static readonly AllowedPermission ManageStaffPayRates = new("ManageStaffPayRates");

    public static readonly AllowedPermission AccessBusinessInformationScreen = new("AccessBusinessInformationScreen");

    public static readonly AllowedPermission AccessGeneralSetupOptionsScreen = new("AccessGeneralSetupOptionsScreen");

    public static readonly AllowedPermission AccessNewsEventsScreen = new("AccessNewsEventsScreen");

    public static readonly AllowedPermission ManageHolidays = new("ManageHolidays");

    public static readonly AllowedPermission ClassAndEventOptionsScreen = new("ClassAndEventOptionsScreen");

    public static readonly AllowedPermission AppointmentOptionsScreen = new("AppointmentOptionsScreen");

    public static readonly AllowedPermission AccessMediaManagementScreen = new("AccessMediaManagementScreen");

    public static readonly AllowedPermission AccessMembershipSetupScreen = new("AccessMembershipSetupScreen");

    public static readonly AllowedPermission ManagePaymentMethods = new("ManagePaymentMethods");

    public static readonly AllowedPermission ManageRoomNumbers = new("ManageRoomNumbers");

    public static readonly AllowedPermission AccessResourceManagementScreen = new("AccessResourceManagementScreen");

    public static readonly AllowedPermission AccessResourcesSchedulingTab = new("AccessResourcesSchedulingTab");

    public static readonly AllowedPermission AccessLinksScreen = new("AccessLinksScreen");

    public static readonly AllowedPermission BulkCancelClientReservations = new("BulkCancelClientReservations");

    public static readonly AllowedPermission FindDuplicateClients = new("FindDuplicateClients");

    public static readonly AllowedPermission MergeDuplicateClients = new("MergeDuplicateClients");

    public static readonly AllowedPermission ManageAutoEmails = new("ManageAutoEmails");

    public static readonly AllowedPermission ManageRevenueCategoriesForServices = new(
        "ManageRevenueCategoriesForServices");

    public static readonly AllowedPermission ManageRevenueCategoriesForProducts = new(
        "ManageRevenueCategoriesForProducts");

    public static readonly AllowedPermission AccessActiveSessionTimesScreen = new("AccessActiveSessionTimesScreen");

    public static readonly AllowedPermission AccessClassSessionTypeScreens = new("AccessClassSessionTypeScreens");

    public static readonly AllowedPermission AccessServiceCategoriesScreen = new("AccessServiceCategoriesScreen");

    public static readonly AllowedPermission ManageSubscriberPricing = new("ManageSubscriberPricing");

    public static readonly AllowedPermission AddIntroOffersOnAcquisitionDashboard = new(
        "AddIntroOffersOnAcquisitionDashboard");

    public static readonly AllowedPermission ManageMindbodyNetworkSettings = new("ManageMindbodyNetworkSettings");

    public static readonly AllowedPermission ManageProducts = new("ManageProducts");

    public static readonly AllowedPermission ViewProductCost = new("ViewProductCost");

    public static readonly AllowedPermission ManageMembershipSettingsForPricing = new(
        "ManageMembershipSettingsForPricing");

    public static readonly AllowedPermission ManagePromotionCodes = new("ManagePromotionCodes");

    public static readonly AllowedPermission EditSales = new("EditSales");

    public static readonly AllowedPermission PrintProductBarcodes = new("PrintProductBarcodes");

    public static readonly AllowedPermission MakeSales = new("MakeSales");

    public static readonly AllowedPermission AddProductsOnRetailScreen = new("AddProductsOnRetailScreen");

    public static readonly AllowedPermission EditSaleDateOnRetailScreen = new("EditSaleDateOnRetailScreen");

    public static readonly AllowedPermission EditSalePriceCountOnRetailScreen = new("EditSalePriceCountOnRetailScreen");

    public static readonly AllowedPermission EditActivationDateOnRetailScreen = new("EditActivationDateOnRetailScreen");

    public static readonly AllowedPermission ApplyCustomDiscountsOnRetailScreen = new(
        "ApplyCustomDiscountsOnRetailScreen");

    public static readonly AllowedPermission PayForAnotherClientOnRetailScreen = new(
        "PayForAnotherClientOnRetailScreen");

    public static readonly AllowedPermission VoidEditPastSales = new("VoidEditPastSales");

    public static readonly AllowedPermission RefundSales = new("RefundSales");

    public static readonly AllowedPermission RefundSalesToCreditCards = new("RefundSalesToCreditCards");

    public static readonly AllowedPermission LocationSwitching = new("LocationSwitching");

    public static readonly AllowedPermission PullReportsForAllLocations = new("PullReportsForAllLocations");

    public static readonly AllowedPermission LogInventory = new("LogInventory");

    public static readonly AllowedPermission AdjustInventory = new("AdjustInventory");

    public static readonly AllowedPermission TransferInventory = new("TransferInventory");

    public static readonly AllowedPermission ManagePurchaseOrders = new("ManagePurchaseOrders");

    public static readonly AllowedPermission ManageLocationLocalization = new("ManageLocationLocalization");

    public static readonly AllowedPermission ManagePermissionGroups = new("ManagePermissionGroups");

    public static readonly AllowedPermission ManageConstantContactSettings = new("ManageConstantContactSettings");

    public static readonly AllowedPermission AccessServicesPricingScreen = new("AccessServicesPricingScreen");

    public static readonly AllowedPermission ManageSemesters = new("ManageSemesters");

    public static readonly AllowedPermission ManageRetentionMarketing = new("ManageRetentionMarketing");

    public static readonly AllowedPermission ManageSubscriberSetupChecklist = new("ManageSubscriberSetupChecklist");

    public static readonly AllowedPermission ViewClassAndEventReservations = new("ViewClassAndEventReservations");

    public static readonly AllowedPermission BookClassesAndEvents = new("BookClassesAndEvents");

    public static readonly AllowedPermission BookClassesAndEventsInThePast = new("BookClassesAndEventsInThePast");

    public static readonly AllowedPermission BookClassesAndEventsWithoutPayment = new(
        "BookClassesAndEventsWithoutPayment");

    public static readonly AllowedPermission CancelClassesAndEvents = new("CancelClassesAndEvents");

    public static readonly AllowedPermission ManageClassNotes = new("ManageClassNotes");

    public static readonly AllowedPermission ViewAppointmentSchedule = new("ViewAppointmentSchedule");

    public static readonly AllowedPermission ViewPersonalAppointmentSchedule = new("ViewPersonalAppointmentSchedule");

    public static readonly AllowedPermission EditPersonalAppointmentSchedule = new("EditPersonalAppointmentSchedule");

    public static readonly AllowedPermission ViewAppointmentDetails = new("ViewAppointmentDetails");

    public static readonly AllowedPermission ManageAppointmentRequests = new("ManageAppointmentRequests");

    public static readonly AllowedPermission BookAppointmentsForOtherStaffMembers = new(
        "BookAppointmentsForOtherStaffMembers");

    public static readonly AllowedPermission BookAppointmentsInThePast = new("BookAppointmentsInThePast");

    public static readonly AllowedPermission ChangeAppointmentDetails = new("ChangeAppointmentDetails");

    public static readonly AllowedPermission UseAnyAppointmentAsAnAddon = new("UseAnyAppointmentAsAnAddon");

    public static readonly AllowedPermission ChangeAppointmentDuration = new("ChangeAppointmentDuration");

    public static readonly AllowedPermission CancelAppointments = new("CancelAppointments");

    public static readonly AllowedPermission ApplyPaymentToAppointments = new("ApplyPaymentToAppointments");

    public static readonly AllowedPermission CheckOutAppointments = new("CheckOutAppointments");

    public static readonly AllowedPermission OverrideAssignedPricing = new("OverrideAssignedPricing");

    public static readonly AllowedPermission ManageAppointmentColors = new("ManageAppointmentColors");

    public static readonly AllowedPermission ViewAllLocationOnClientLookupScreen = new(
        "ViewAllLocationOnClientLookupScreen");

    public static readonly AllowedPermission AddClient = new("AddClient");

    public static readonly AllowedPermission ViewClientProfileScreen = new("ViewClientProfileScreen");

    public static readonly AllowedPermission EditClientProfileScreen = new("EditClientProfileScreen");

    public static readonly AllowedPermission AssignClientIndexes = new("AssignClientIndexes");

    public static readonly AllowedPermission ManageClientSuspensions = new("ManageClientSuspensions");

    public static readonly AllowedPermission ViewClientPastVisits = new("ViewClientPastVisits");

    public static readonly AllowedPermission ViewClientAccountAndPurchaseHistory = new(
        "ViewClientAccountAndPurchaseHistory");

    public static readonly AllowedPermission EditClientServiceDurationAndAssignedVisits = new(
        "EditClientServiceDurationAndAssignedVisits");

    public static readonly AllowedPermission EditClientServiceSessionCount = new("EditClientServiceSessionCount");

    public static readonly AllowedPermission IgnoreServiceCategoriesWhenReassigningPayment = new(
        "IgnoreServiceCategoriesWhenReassigningPayment");

    public static readonly AllowedPermission ViewClientAutoPaySchedules = new("ViewClientAutoPaySchedules");

    public static readonly AllowedPermission ManageClientAutoPaySchedules = new("ManageClientAutoPaySchedules");

    public static readonly AllowedPermission ViewClientDocuments = new("ViewClientDocuments");

    public static readonly AllowedPermission AddClientDocuments = new("AddClientDocuments");

    public static readonly AllowedPermission DeleteClientDocuments = new("DeleteClientDocuments");

    public static readonly AllowedPermission ViewClientFutureVisits = new("ViewClientFutureVisits");

    public static readonly AllowedPermission ViewClientBillingInformation = new("ViewClientBillingInformation");

    public static readonly AllowedPermission EditClientBillingInformation = new("EditClientBillingInformation");

    public static readonly AllowedPermission ManageClientLogins = new("ManageClientLogins");

    public static readonly AllowedPermission UnassignClientGiftCards = new("UnassignClientGiftCards");

    public static readonly AllowedPermission IgnoreCancellationPolicy = new("IgnoreCancellationPolicy");

    public static readonly AllowedPermission LaunchSignInScreen = new("LaunchSignInScreen");

    public static readonly AllowedPermission DeleteAndTerminateClientContracts = new(
        "DeleteAndTerminateClientContracts");

    public static readonly AllowedPermission ReleaseContractDeposits = new("ReleaseContractDeposits");

    public static readonly AllowedPermission AutoRenewAndSuspendContracts = new("AutoRenewAndSuspendContracts");

    public static readonly AllowedPermission ManageClassTests = new("ManageClassTests");

    public static readonly AllowedPermission ScheduleClassTests = new("ScheduleClassTests");

    public static readonly AllowedPermission ManageClientRequiredFields = new("ManageClientRequiredFields");

    public static readonly AllowedPermission ManageClientAlerts = new("ManageClientAlerts");

    public static readonly AllowedPermission ManageClientTypesAndClientIndexes = new(
        "ManageClientTypesAndClientIndexes");

    public static readonly AllowedPermission ManageClientReferralTypes = new("ManageClientReferralTypes");

    public static readonly AllowedPermission ManageClientRelationshipTypes = new("ManageClientRelationshipTypes");

    public static readonly AllowedPermission ManageClientGenders = new("ManageClientGenders");

    public static readonly AllowedPermission ClientAcquisitionAndAnalyticsDashboards = new(
        "ClientAcquisitionAndAnalyticsDashboards");

    public static readonly AllowedPermission ViewRetentionMarketingDashboard = new("ViewRetentionMarketingDashboard");

    public static readonly AllowedPermission ExportReports = new("ExportReports");

    public static readonly AllowedPermission ManageTaggedClients = new("ManageTaggedClients");

    public static readonly AllowedPermission StaffPhoneBookReport = new("StaffPhoneBookReport");

    public static readonly AllowedPermission ScheduleAtAGlanceReportForAllStaff = new(
        "ScheduleAtAGlanceReportForAllStaff");

    public static readonly AllowedPermission PersonalScheduleAtAGlanceReport = new("PersonalScheduleAtAGlanceReport");

    public static readonly AllowedPermission AttendanceWithRevenueReport = new("AttendanceWithRevenueReport");

    public static readonly AllowedPermission CancellationsReport = new("CancellationsReport");

    public static readonly AllowedPermission PersonalCancellationsReport = new("PersonalCancellationsReport");

    public static readonly AllowedPermission AccountBalancesReport = new("AccountBalancesReport");

    public static readonly AllowedPermission BulkAutoPaySchedulingFromAccountBalancesReport = new(
        "BulkAutoPaySchedulingFromAccountBalancesReport");

    public static readonly AllowedPermission EventInvoicesReport = new("EventInvoicesReport");

    public static readonly AllowedPermission CashDrawerReportCurrentDate = new("CashDrawerReportCurrentDate");

    public static readonly AllowedPermission CashDrawerReportAnyDate = new("CashDrawerReportAnyDate");

    public static readonly AllowedPermission DailyCloseoutReport = new("DailyCloseoutReport");

    public static readonly AllowedPermission SalesReports = new("SalesReports");

    public static readonly AllowedPermission SalesBySupplierAndProductReports = new("SalesBySupplierAndProductReports");

    public static readonly AllowedPermission PromoteFeesReport = new("PromoteFeesReport");

    public static readonly AllowedPermission GiftCardsReport = new("GiftCardsReport");

    public static readonly AllowedPermission InventoryReports = new("InventoryReports");

    public static readonly AllowedPermission MarketingReports = new("MarketingReports");

    public static readonly AllowedPermission AnalysisReports = new("AnalysisReports");

    public static readonly AllowedPermission ClientIndexesReports = new("ClientIndexesReports");

    public static readonly AllowedPermission PayrollReportsForAllStaff = new("PayrollReportsForAllStaff");

    public static readonly AllowedPermission PersonalPayrollReports = new("PersonalPayrollReports");

    public static readonly AllowedPermission StaffPerformanceReports = new("StaffPerformanceReports");

    public static readonly AllowedPermission OnlineMetricsReport = new("OnlineMetricsReport");

    public static readonly AllowedPermission RetentionManagementReport = new("RetentionManagementReport");

    public static readonly AllowedPermission EntryLogsReport = new("EntryLogsReport");

    public static readonly AllowedPermission StaffActivityLogReport = new("StaffActivityLogReport");

    public static readonly AllowedPermission MembershipReport = new("MembershipReport");

    public static readonly AllowedPermission ManageOnlineOrdersReport = new("ManageOnlineOrdersReport");

    public static readonly AllowedPermission TasksReport = new("TasksReport");

    public static readonly AllowedPermission ClockSelfInAndOut = new("ClockSelfInAndOut");

    public static readonly AllowedPermission ClockOthersInAndOut = new("ClockOthersInAndOut");

    public static readonly AllowedPermission AccessTimeclockReport = new("AccessTimeclockReport");

    public static readonly AllowedPermission ManageTimeClocks = new("ManageTimeClocks");

    public static readonly AllowedPermission ManageTimeClockTasks = new("ManageTimeClockTasks");

    public static readonly AllowedPermission ManageContactLogTypes = new("ManageContactLogTypes");

    public static readonly AllowedPermission ViewContactLogs = new("ViewContactLogs");

    public static readonly AllowedPermission AddContactLogs = new("AddContactLogs");

    public static readonly AllowedPermission EditOtherStaffMemberContactLogs = new("EditOtherStaffMemberContactLogs");

    public static readonly AllowedPermission DeleteContactLogs = new("DeleteContactLogs");

    public static readonly AllowedPermission ContactLogAnalysisReport = new("ContactLogAnalysisReport");

    public static readonly AllowedPermission SalesForecastReport = new("SalesForecastReport");

    public static readonly AllowedPermission ViewAllClients = new("ViewAllClients");

    public static readonly AllowedPermission ManageClientSalesReps = new("ManageClientSalesReps");

    public static readonly AllowedPermission CreateRetailTickets = new("CreateRetailTickets");

    public static readonly AllowedPermission EditRetailTickets = new("EditRetailTickets");

    public static readonly AllowedPermission ManageTaskAssignments = new("ManageTaskAssignments");

    public static readonly AllowedPermission MerchantAccountReports = new("MerchantAccountReports");

    public static readonly AllowedPermission VoidCreditCardTransactions = new("VoidCreditCardTransactions");

    public static readonly AllowedPermission SettleCreditCardTransactions = new("SettleCreditCardTransactions");

    public static readonly AllowedPermission UseStoredCreditCards = new("UseStoredCreditCards");

    public static readonly AllowedPermission ManageAutoPays = new("ManageAutoPays");

    public static readonly AllowedPermission ViewPersonalReviews = new("ViewPersonalReviews");

    public static readonly AllowedPermission ViewOthersReviews = new("ViewOthersReviews");

    public static readonly AllowedPermission ViewClientNamesOnReviewReport = new("ViewClientNamesOnReviewReport");

    public static readonly AllowedPermission EmailClientsFromReviewReport = new("EmailClientsFromReviewReport");

    public static readonly AllowedPermission FlagReviewForRemoval = new("FlagReviewForRemoval");

    public static readonly AllowedPermission RespondPubliclyToReviews = new("RespondPubliclyToReviews");

    public static readonly AllowedPermission ViewMyStatsCoachPortal = new("ViewMyStatsCoachPortal");

    public static readonly AllowedPermission ManageMyStatsCoachPortal = new("ManageMyStatsCoachPortal");

    public TResult Match<TResult>(Func<TResult> onManageClassAndEventDescriptions,
        Func<TResult> onManageClassSchedules,
        Func<TResult> onScheduleFreeClassesAndEvents,
        Func<TResult> onScheduleResourcesForClassesAndEvents,
        Func<TResult> onSubstituteClassAndEventTeachers,
        Func<TResult> onBulkEditClassSchedules,
        Func<TResult> onAddStaffMembers,
        Func<TResult> onManagePersonalInfoForStaff,
        Func<TResult> onManageStaffSettings,
        Func<TResult> onManageStaffLogins,
        Func<TResult> onManageStaffSchedules,
        Func<TResult> onManageStaffPayRates,
        Func<TResult> onAccessBusinessInformationScreen,
        Func<TResult> onAccessGeneralSetupOptionsScreen,
        Func<TResult> onAccessNewsEventsScreen,
        Func<TResult> onManageHolidays,
        Func<TResult> onClassAndEventOptionsScreen,
        Func<TResult> onAppointmentOptionsScreen,
        Func<TResult> onAccessMediaManagementScreen,
        Func<TResult> onAccessMembershipSetupScreen,
        Func<TResult> onManagePaymentMethods,
        Func<TResult> onManageRoomNumbers,
        Func<TResult> onAccessResourceManagementScreen,
        Func<TResult> onAccessResourcesSchedulingTab,
        Func<TResult> onAccessLinksScreen,
        Func<TResult> onBulkCancelClientReservations,
        Func<TResult> onFindDuplicateClients,
        Func<TResult> onMergeDuplicateClients,
        Func<TResult> onManageAutoEmails,
        Func<TResult> onManageRevenueCategoriesForServices,
        Func<TResult> onManageRevenueCategoriesForProducts,
        Func<TResult> onAccessActiveSessionTimesScreen,
        Func<TResult> onAccessClassSessionTypeScreens,
        Func<TResult> onAccessServiceCategoriesScreen,
        Func<TResult> onManageSubscriberPricing,
        Func<TResult> onAddIntroOffersOnAcquisitionDashboard,
        Func<TResult> onManageMindbodyNetworkSettings,
        Func<TResult> onManageProducts,
        Func<TResult> onViewProductCost,
        Func<TResult> onManageMembershipSettingsForPricing,
        Func<TResult> onManagePromotionCodes,
        Func<TResult> onEditSales,
        Func<TResult> onPrintProductBarcodes,
        Func<TResult> onMakeSales,
        Func<TResult> onAddProductsOnRetailScreen,
        Func<TResult> onEditSaleDateOnRetailScreen,
        Func<TResult> onEditSalePriceCountOnRetailScreen,
        Func<TResult> onEditActivationDateOnRetailScreen,
        Func<TResult> onApplyCustomDiscountsOnRetailScreen,
        Func<TResult> onPayForAnotherClientOnRetailScreen,
        Func<TResult> onVoidEditPastSales,
        Func<TResult> onRefundSales,
        Func<TResult> onRefundSalesToCreditCards,
        Func<TResult> onLocationSwitching,
        Func<TResult> onPullReportsForAllLocations,
        Func<TResult> onLogInventory,
        Func<TResult> onAdjustInventory,
        Func<TResult> onTransferInventory,
        Func<TResult> onManagePurchaseOrders,
        Func<TResult> onManageLocationLocalization,
        Func<TResult> onManagePermissionGroups,
        Func<TResult> onManageConstantContactSettings,
        Func<TResult> onAccessServicesPricingScreen,
        Func<TResult> onManageSemesters,
        Func<TResult> onManageRetentionMarketing,
        Func<TResult> onManageSubscriberSetupChecklist,
        Func<TResult> onViewClassAndEventReservations,
        Func<TResult> onBookClassesAndEvents,
        Func<TResult> onBookClassesAndEventsInThePast,
        Func<TResult> onBookClassesAndEventsWithoutPayment,
        Func<TResult> onCancelClassesAndEvents,
        Func<TResult> onManageClassNotes,
        Func<TResult> onViewAppointmentSchedule,
        Func<TResult> onViewPersonalAppointmentSchedule,
        Func<TResult> onEditPersonalAppointmentSchedule,
        Func<TResult> onViewAppointmentDetails,
        Func<TResult> onManageAppointmentRequests,
        Func<TResult> onBookAppointmentsForOtherStaffMembers,
        Func<TResult> onBookAppointmentsInThePast,
        Func<TResult> onChangeAppointmentDetails,
        Func<TResult> onUseAnyAppointmentAsAnAddon,
        Func<TResult> onChangeAppointmentDuration,
        Func<TResult> onCancelAppointments,
        Func<TResult> onApplyPaymentToAppointments,
        Func<TResult> onCheckOutAppointments,
        Func<TResult> onOverrideAssignedPricing,
        Func<TResult> onManageAppointmentColors,
        Func<TResult> onViewAllLocationOnClientLookupScreen,
        Func<TResult> onAddClient,
        Func<TResult> onViewClientProfileScreen,
        Func<TResult> onEditClientProfileScreen,
        Func<TResult> onAssignClientIndexes,
        Func<TResult> onManageClientSuspensions,
        Func<TResult> onViewClientPastVisits,
        Func<TResult> onViewClientAccountAndPurchaseHistory,
        Func<TResult> onEditClientServiceDurationAndAssignedVisits,
        Func<TResult> onEditClientServiceSessionCount,
        Func<TResult> onIgnoreServiceCategoriesWhenReassigningPayment,
        Func<TResult> onViewClientAutoPaySchedules,
        Func<TResult> onManageClientAutoPaySchedules,
        Func<TResult> onViewClientDocuments,
        Func<TResult> onAddClientDocuments,
        Func<TResult> onDeleteClientDocuments,
        Func<TResult> onViewClientFutureVisits,
        Func<TResult> onViewClientBillingInformation,
        Func<TResult> onEditClientBillingInformation,
        Func<TResult> onManageClientLogins,
        Func<TResult> onUnassignClientGiftCards,
        Func<TResult> onIgnoreCancellationPolicy,
        Func<TResult> onLaunchSignInScreen,
        Func<TResult> onDeleteAndTerminateClientContracts,
        Func<TResult> onReleaseContractDeposits,
        Func<TResult> onAutoRenewAndSuspendContracts,
        Func<TResult> onManageClassTests,
        Func<TResult> onScheduleClassTests,
        Func<TResult> onManageClientRequiredFields,
        Func<TResult> onManageClientAlerts,
        Func<TResult> onManageClientTypesAndClientIndexes,
        Func<TResult> onManageClientReferralTypes,
        Func<TResult> onManageClientRelationshipTypes,
        Func<TResult> onManageClientGenders,
        Func<TResult> onClientAcquisitionAndAnalyticsDashboards,
        Func<TResult> onViewRetentionMarketingDashboard,
        Func<TResult> onExportReports,
        Func<TResult> onManageTaggedClients,
        Func<TResult> onStaffPhoneBookReport,
        Func<TResult> onScheduleAtAGlanceReportForAllStaff,
        Func<TResult> onPersonalScheduleAtAGlanceReport,
        Func<TResult> onAttendanceWithRevenueReport,
        Func<TResult> onCancellationsReport,
        Func<TResult> onPersonalCancellationsReport,
        Func<TResult> onAccountBalancesReport,
        Func<TResult> onBulkAutoPaySchedulingFromAccountBalancesReport,
        Func<TResult> onEventInvoicesReport,
        Func<TResult> onCashDrawerReportCurrentDate,
        Func<TResult> onCashDrawerReportAnyDate,
        Func<TResult> onDailyCloseoutReport,
        Func<TResult> onSalesReports,
        Func<TResult> onSalesBySupplierAndProductReports,
        Func<TResult> onPromoteFeesReport,
        Func<TResult> onGiftCardsReport,
        Func<TResult> onInventoryReports,
        Func<TResult> onMarketingReports,
        Func<TResult> onAnalysisReports,
        Func<TResult> onClientIndexesReports,
        Func<TResult> onPayrollReportsForAllStaff,
        Func<TResult> onPersonalPayrollReports,
        Func<TResult> onStaffPerformanceReports,
        Func<TResult> onOnlineMetricsReport,
        Func<TResult> onRetentionManagementReport,
        Func<TResult> onEntryLogsReport,
        Func<TResult> onStaffActivityLogReport,
        Func<TResult> onMembershipReport,
        Func<TResult> onManageOnlineOrdersReport,
        Func<TResult> onTasksReport,
        Func<TResult> onClockSelfInAndOut,
        Func<TResult> onClockOthersInAndOut,
        Func<TResult> onAccessTimeclockReport,
        Func<TResult> onManageTimeClocks,
        Func<TResult> onManageTimeClockTasks,
        Func<TResult> onManageContactLogTypes,
        Func<TResult> onViewContactLogs,
        Func<TResult> onAddContactLogs,
        Func<TResult> onEditOtherStaffMemberContactLogs,
        Func<TResult> onDeleteContactLogs,
        Func<TResult> onContactLogAnalysisReport,
        Func<TResult> onSalesForecastReport,
        Func<TResult> onViewAllClients,
        Func<TResult> onManageClientSalesReps,
        Func<TResult> onCreateRetailTickets,
        Func<TResult> onEditRetailTickets,
        Func<TResult> onManageTaskAssignments,
        Func<TResult> onMerchantAccountReports,
        Func<TResult> onVoidCreditCardTransactions,
        Func<TResult> onSettleCreditCardTransactions,
        Func<TResult> onUseStoredCreditCards,
        Func<TResult> onManageAutoPays,
        Func<TResult> onViewPersonalReviews,
        Func<TResult> onViewOthersReviews,
        Func<TResult> onViewClientNamesOnReviewReport,
        Func<TResult> onEmailClientsFromReviewReport,
        Func<TResult> onFlagReviewForRemoval,
        Func<TResult> onRespondPubliclyToReviews,
        Func<TResult> onViewMyStatsCoachPortal,
        Func<TResult> onManageMyStatsCoachPortal,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ManageClassAndEventDescriptions => onManageClassAndEventDescriptions(),
            _ when this == ManageClassSchedules => onManageClassSchedules(),
            _ when this == ScheduleFreeClassesAndEvents => onScheduleFreeClassesAndEvents(),
            _ when this == ScheduleResourcesForClassesAndEvents => onScheduleResourcesForClassesAndEvents(),
            _ when this == SubstituteClassAndEventTeachers => onSubstituteClassAndEventTeachers(),
            _ when this == BulkEditClassSchedules => onBulkEditClassSchedules(),
            _ when this == AddStaffMembers => onAddStaffMembers(),
            _ when this == ManagePersonalInfoForStaff => onManagePersonalInfoForStaff(),
            _ when this == ManageStaffSettings => onManageStaffSettings(),
            _ when this == ManageStaffLogins => onManageStaffLogins(),
            _ when this == ManageStaffSchedules => onManageStaffSchedules(),
            _ when this == ManageStaffPayRates => onManageStaffPayRates(),
            _ when this == AccessBusinessInformationScreen => onAccessBusinessInformationScreen(),
            _ when this == AccessGeneralSetupOptionsScreen => onAccessGeneralSetupOptionsScreen(),
            _ when this == AccessNewsEventsScreen => onAccessNewsEventsScreen(),
            _ when this == ManageHolidays => onManageHolidays(),
            _ when this == ClassAndEventOptionsScreen => onClassAndEventOptionsScreen(),
            _ when this == AppointmentOptionsScreen => onAppointmentOptionsScreen(),
            _ when this == AccessMediaManagementScreen => onAccessMediaManagementScreen(),
            _ when this == AccessMembershipSetupScreen => onAccessMembershipSetupScreen(),
            _ when this == ManagePaymentMethods => onManagePaymentMethods(),
            _ when this == ManageRoomNumbers => onManageRoomNumbers(),
            _ when this == AccessResourceManagementScreen => onAccessResourceManagementScreen(),
            _ when this == AccessResourcesSchedulingTab => onAccessResourcesSchedulingTab(),
            _ when this == AccessLinksScreen => onAccessLinksScreen(),
            _ when this == BulkCancelClientReservations => onBulkCancelClientReservations(),
            _ when this == FindDuplicateClients => onFindDuplicateClients(),
            _ when this == MergeDuplicateClients => onMergeDuplicateClients(),
            _ when this == ManageAutoEmails => onManageAutoEmails(),
            _ when this == ManageRevenueCategoriesForServices => onManageRevenueCategoriesForServices(),
            _ when this == ManageRevenueCategoriesForProducts => onManageRevenueCategoriesForProducts(),
            _ when this == AccessActiveSessionTimesScreen => onAccessActiveSessionTimesScreen(),
            _ when this == AccessClassSessionTypeScreens => onAccessClassSessionTypeScreens(),
            _ when this == AccessServiceCategoriesScreen => onAccessServiceCategoriesScreen(),
            _ when this == ManageSubscriberPricing => onManageSubscriberPricing(),
            _ when this == AddIntroOffersOnAcquisitionDashboard => onAddIntroOffersOnAcquisitionDashboard(),
            _ when this == ManageMindbodyNetworkSettings => onManageMindbodyNetworkSettings(),
            _ when this == ManageProducts => onManageProducts(),
            _ when this == ViewProductCost => onViewProductCost(),
            _ when this == ManageMembershipSettingsForPricing => onManageMembershipSettingsForPricing(),
            _ when this == ManagePromotionCodes => onManagePromotionCodes(),
            _ when this == EditSales => onEditSales(),
            _ when this == PrintProductBarcodes => onPrintProductBarcodes(),
            _ when this == MakeSales => onMakeSales(),
            _ when this == AddProductsOnRetailScreen => onAddProductsOnRetailScreen(),
            _ when this == EditSaleDateOnRetailScreen => onEditSaleDateOnRetailScreen(),
            _ when this == EditSalePriceCountOnRetailScreen => onEditSalePriceCountOnRetailScreen(),
            _ when this == EditActivationDateOnRetailScreen => onEditActivationDateOnRetailScreen(),
            _ when this == ApplyCustomDiscountsOnRetailScreen => onApplyCustomDiscountsOnRetailScreen(),
            _ when this == PayForAnotherClientOnRetailScreen => onPayForAnotherClientOnRetailScreen(),
            _ when this == VoidEditPastSales => onVoidEditPastSales(),
            _ when this == RefundSales => onRefundSales(),
            _ when this == RefundSalesToCreditCards => onRefundSalesToCreditCards(),
            _ when this == LocationSwitching => onLocationSwitching(),
            _ when this == PullReportsForAllLocations => onPullReportsForAllLocations(),
            _ when this == LogInventory => onLogInventory(),
            _ when this == AdjustInventory => onAdjustInventory(),
            _ when this == TransferInventory => onTransferInventory(),
            _ when this == ManagePurchaseOrders => onManagePurchaseOrders(),
            _ when this == ManageLocationLocalization => onManageLocationLocalization(),
            _ when this == ManagePermissionGroups => onManagePermissionGroups(),
            _ when this == ManageConstantContactSettings => onManageConstantContactSettings(),
            _ when this == AccessServicesPricingScreen => onAccessServicesPricingScreen(),
            _ when this == ManageSemesters => onManageSemesters(),
            _ when this == ManageRetentionMarketing => onManageRetentionMarketing(),
            _ when this == ManageSubscriberSetupChecklist => onManageSubscriberSetupChecklist(),
            _ when this == ViewClassAndEventReservations => onViewClassAndEventReservations(),
            _ when this == BookClassesAndEvents => onBookClassesAndEvents(),
            _ when this == BookClassesAndEventsInThePast => onBookClassesAndEventsInThePast(),
            _ when this == BookClassesAndEventsWithoutPayment => onBookClassesAndEventsWithoutPayment(),
            _ when this == CancelClassesAndEvents => onCancelClassesAndEvents(),
            _ when this == ManageClassNotes => onManageClassNotes(),
            _ when this == ViewAppointmentSchedule => onViewAppointmentSchedule(),
            _ when this == ViewPersonalAppointmentSchedule => onViewPersonalAppointmentSchedule(),
            _ when this == EditPersonalAppointmentSchedule => onEditPersonalAppointmentSchedule(),
            _ when this == ViewAppointmentDetails => onViewAppointmentDetails(),
            _ when this == ManageAppointmentRequests => onManageAppointmentRequests(),
            _ when this == BookAppointmentsForOtherStaffMembers => onBookAppointmentsForOtherStaffMembers(),
            _ when this == BookAppointmentsInThePast => onBookAppointmentsInThePast(),
            _ when this == ChangeAppointmentDetails => onChangeAppointmentDetails(),
            _ when this == UseAnyAppointmentAsAnAddon => onUseAnyAppointmentAsAnAddon(),
            _ when this == ChangeAppointmentDuration => onChangeAppointmentDuration(),
            _ when this == CancelAppointments => onCancelAppointments(),
            _ when this == ApplyPaymentToAppointments => onApplyPaymentToAppointments(),
            _ when this == CheckOutAppointments => onCheckOutAppointments(),
            _ when this == OverrideAssignedPricing => onOverrideAssignedPricing(),
            _ when this == ManageAppointmentColors => onManageAppointmentColors(),
            _ when this == ViewAllLocationOnClientLookupScreen => onViewAllLocationOnClientLookupScreen(),
            _ when this == AddClient => onAddClient(),
            _ when this == ViewClientProfileScreen => onViewClientProfileScreen(),
            _ when this == EditClientProfileScreen => onEditClientProfileScreen(),
            _ when this == AssignClientIndexes => onAssignClientIndexes(),
            _ when this == ManageClientSuspensions => onManageClientSuspensions(),
            _ when this == ViewClientPastVisits => onViewClientPastVisits(),
            _ when this == ViewClientAccountAndPurchaseHistory => onViewClientAccountAndPurchaseHistory(),
            _ when this == EditClientServiceDurationAndAssignedVisits => onEditClientServiceDurationAndAssignedVisits(),
            _ when this == EditClientServiceSessionCount => onEditClientServiceSessionCount(),
            _ when this ==
                IgnoreServiceCategoriesWhenReassigningPayment => onIgnoreServiceCategoriesWhenReassigningPayment(),
            _ when this == ViewClientAutoPaySchedules => onViewClientAutoPaySchedules(),
            _ when this == ManageClientAutoPaySchedules => onManageClientAutoPaySchedules(),
            _ when this == ViewClientDocuments => onViewClientDocuments(),
            _ when this == AddClientDocuments => onAddClientDocuments(),
            _ when this == DeleteClientDocuments => onDeleteClientDocuments(),
            _ when this == ViewClientFutureVisits => onViewClientFutureVisits(),
            _ when this == ViewClientBillingInformation => onViewClientBillingInformation(),
            _ when this == EditClientBillingInformation => onEditClientBillingInformation(),
            _ when this == ManageClientLogins => onManageClientLogins(),
            _ when this == UnassignClientGiftCards => onUnassignClientGiftCards(),
            _ when this == IgnoreCancellationPolicy => onIgnoreCancellationPolicy(),
            _ when this == LaunchSignInScreen => onLaunchSignInScreen(),
            _ when this == DeleteAndTerminateClientContracts => onDeleteAndTerminateClientContracts(),
            _ when this == ReleaseContractDeposits => onReleaseContractDeposits(),
            _ when this == AutoRenewAndSuspendContracts => onAutoRenewAndSuspendContracts(),
            _ when this == ManageClassTests => onManageClassTests(),
            _ when this == ScheduleClassTests => onScheduleClassTests(),
            _ when this == ManageClientRequiredFields => onManageClientRequiredFields(),
            _ when this == ManageClientAlerts => onManageClientAlerts(),
            _ when this == ManageClientTypesAndClientIndexes => onManageClientTypesAndClientIndexes(),
            _ when this == ManageClientReferralTypes => onManageClientReferralTypes(),
            _ when this == ManageClientRelationshipTypes => onManageClientRelationshipTypes(),
            _ when this == ManageClientGenders => onManageClientGenders(),
            _ when this == ClientAcquisitionAndAnalyticsDashboards => onClientAcquisitionAndAnalyticsDashboards(),
            _ when this == ViewRetentionMarketingDashboard => onViewRetentionMarketingDashboard(),
            _ when this == ExportReports => onExportReports(),
            _ when this == ManageTaggedClients => onManageTaggedClients(),
            _ when this == StaffPhoneBookReport => onStaffPhoneBookReport(),
            _ when this == ScheduleAtAGlanceReportForAllStaff => onScheduleAtAGlanceReportForAllStaff(),
            _ when this == PersonalScheduleAtAGlanceReport => onPersonalScheduleAtAGlanceReport(),
            _ when this == AttendanceWithRevenueReport => onAttendanceWithRevenueReport(),
            _ when this == CancellationsReport => onCancellationsReport(),
            _ when this == PersonalCancellationsReport => onPersonalCancellationsReport(),
            _ when this == AccountBalancesReport => onAccountBalancesReport(),
            _ when this ==
                BulkAutoPaySchedulingFromAccountBalancesReport => onBulkAutoPaySchedulingFromAccountBalancesReport(),
            _ when this == EventInvoicesReport => onEventInvoicesReport(),
            _ when this == CashDrawerReportCurrentDate => onCashDrawerReportCurrentDate(),
            _ when this == CashDrawerReportAnyDate => onCashDrawerReportAnyDate(),
            _ when this == DailyCloseoutReport => onDailyCloseoutReport(),
            _ when this == SalesReports => onSalesReports(),
            _ when this == SalesBySupplierAndProductReports => onSalesBySupplierAndProductReports(),
            _ when this == PromoteFeesReport => onPromoteFeesReport(),
            _ when this == GiftCardsReport => onGiftCardsReport(),
            _ when this == InventoryReports => onInventoryReports(),
            _ when this == MarketingReports => onMarketingReports(),
            _ when this == AnalysisReports => onAnalysisReports(),
            _ when this == ClientIndexesReports => onClientIndexesReports(),
            _ when this == PayrollReportsForAllStaff => onPayrollReportsForAllStaff(),
            _ when this == PersonalPayrollReports => onPersonalPayrollReports(),
            _ when this == StaffPerformanceReports => onStaffPerformanceReports(),
            _ when this == OnlineMetricsReport => onOnlineMetricsReport(),
            _ when this == RetentionManagementReport => onRetentionManagementReport(),
            _ when this == EntryLogsReport => onEntryLogsReport(),
            _ when this == StaffActivityLogReport => onStaffActivityLogReport(),
            _ when this == MembershipReport => onMembershipReport(),
            _ when this == ManageOnlineOrdersReport => onManageOnlineOrdersReport(),
            _ when this == TasksReport => onTasksReport(),
            _ when this == ClockSelfInAndOut => onClockSelfInAndOut(),
            _ when this == ClockOthersInAndOut => onClockOthersInAndOut(),
            _ when this == AccessTimeclockReport => onAccessTimeclockReport(),
            _ when this == ManageTimeClocks => onManageTimeClocks(),
            _ when this == ManageTimeClockTasks => onManageTimeClockTasks(),
            _ when this == ManageContactLogTypes => onManageContactLogTypes(),
            _ when this == ViewContactLogs => onViewContactLogs(),
            _ when this == AddContactLogs => onAddContactLogs(),
            _ when this == EditOtherStaffMemberContactLogs => onEditOtherStaffMemberContactLogs(),
            _ when this == DeleteContactLogs => onDeleteContactLogs(),
            _ when this == ContactLogAnalysisReport => onContactLogAnalysisReport(),
            _ when this == SalesForecastReport => onSalesForecastReport(),
            _ when this == ViewAllClients => onViewAllClients(),
            _ when this == ManageClientSalesReps => onManageClientSalesReps(),
            _ when this == CreateRetailTickets => onCreateRetailTickets(),
            _ when this == EditRetailTickets => onEditRetailTickets(),
            _ when this == ManageTaskAssignments => onManageTaskAssignments(),
            _ when this == MerchantAccountReports => onMerchantAccountReports(),
            _ when this == VoidCreditCardTransactions => onVoidCreditCardTransactions(),
            _ when this == SettleCreditCardTransactions => onSettleCreditCardTransactions(),
            _ when this == UseStoredCreditCards => onUseStoredCreditCards(),
            _ when this == ManageAutoPays => onManageAutoPays(),
            _ when this == ViewPersonalReviews => onViewPersonalReviews(),
            _ when this == ViewOthersReviews => onViewOthersReviews(),
            _ when this == ViewClientNamesOnReviewReport => onViewClientNamesOnReviewReport(),
            _ when this == EmailClientsFromReviewReport => onEmailClientsFromReviewReport(),
            _ when this == FlagReviewForRemoval => onFlagReviewForRemoval(),
            _ when this == RespondPubliclyToReviews => onRespondPubliclyToReviews(),
            _ when this == ViewMyStatsCoachPortal => onViewMyStatsCoachPortal(),
            _ when this == ManageMyStatsCoachPortal => onManageMyStatsCoachPortal(),
            _ => otherwise(Value)
        };

    public void Match(Action onManageClassAndEventDescriptions,
        Action onManageClassSchedules,
        Action onScheduleFreeClassesAndEvents,
        Action onScheduleResourcesForClassesAndEvents,
        Action onSubstituteClassAndEventTeachers,
        Action onBulkEditClassSchedules,
        Action onAddStaffMembers,
        Action onManagePersonalInfoForStaff,
        Action onManageStaffSettings,
        Action onManageStaffLogins,
        Action onManageStaffSchedules,
        Action onManageStaffPayRates,
        Action onAccessBusinessInformationScreen,
        Action onAccessGeneralSetupOptionsScreen,
        Action onAccessNewsEventsScreen,
        Action onManageHolidays,
        Action onClassAndEventOptionsScreen,
        Action onAppointmentOptionsScreen,
        Action onAccessMediaManagementScreen,
        Action onAccessMembershipSetupScreen,
        Action onManagePaymentMethods,
        Action onManageRoomNumbers,
        Action onAccessResourceManagementScreen,
        Action onAccessResourcesSchedulingTab,
        Action onAccessLinksScreen,
        Action onBulkCancelClientReservations,
        Action onFindDuplicateClients,
        Action onMergeDuplicateClients,
        Action onManageAutoEmails,
        Action onManageRevenueCategoriesForServices,
        Action onManageRevenueCategoriesForProducts,
        Action onAccessActiveSessionTimesScreen,
        Action onAccessClassSessionTypeScreens,
        Action onAccessServiceCategoriesScreen,
        Action onManageSubscriberPricing,
        Action onAddIntroOffersOnAcquisitionDashboard,
        Action onManageMindbodyNetworkSettings,
        Action onManageProducts,
        Action onViewProductCost,
        Action onManageMembershipSettingsForPricing,
        Action onManagePromotionCodes,
        Action onEditSales,
        Action onPrintProductBarcodes,
        Action onMakeSales,
        Action onAddProductsOnRetailScreen,
        Action onEditSaleDateOnRetailScreen,
        Action onEditSalePriceCountOnRetailScreen,
        Action onEditActivationDateOnRetailScreen,
        Action onApplyCustomDiscountsOnRetailScreen,
        Action onPayForAnotherClientOnRetailScreen,
        Action onVoidEditPastSales,
        Action onRefundSales,
        Action onRefundSalesToCreditCards,
        Action onLocationSwitching,
        Action onPullReportsForAllLocations,
        Action onLogInventory,
        Action onAdjustInventory,
        Action onTransferInventory,
        Action onManagePurchaseOrders,
        Action onManageLocationLocalization,
        Action onManagePermissionGroups,
        Action onManageConstantContactSettings,
        Action onAccessServicesPricingScreen,
        Action onManageSemesters,
        Action onManageRetentionMarketing,
        Action onManageSubscriberSetupChecklist,
        Action onViewClassAndEventReservations,
        Action onBookClassesAndEvents,
        Action onBookClassesAndEventsInThePast,
        Action onBookClassesAndEventsWithoutPayment,
        Action onCancelClassesAndEvents,
        Action onManageClassNotes,
        Action onViewAppointmentSchedule,
        Action onViewPersonalAppointmentSchedule,
        Action onEditPersonalAppointmentSchedule,
        Action onViewAppointmentDetails,
        Action onManageAppointmentRequests,
        Action onBookAppointmentsForOtherStaffMembers,
        Action onBookAppointmentsInThePast,
        Action onChangeAppointmentDetails,
        Action onUseAnyAppointmentAsAnAddon,
        Action onChangeAppointmentDuration,
        Action onCancelAppointments,
        Action onApplyPaymentToAppointments,
        Action onCheckOutAppointments,
        Action onOverrideAssignedPricing,
        Action onManageAppointmentColors,
        Action onViewAllLocationOnClientLookupScreen,
        Action onAddClient,
        Action onViewClientProfileScreen,
        Action onEditClientProfileScreen,
        Action onAssignClientIndexes,
        Action onManageClientSuspensions,
        Action onViewClientPastVisits,
        Action onViewClientAccountAndPurchaseHistory,
        Action onEditClientServiceDurationAndAssignedVisits,
        Action onEditClientServiceSessionCount,
        Action onIgnoreServiceCategoriesWhenReassigningPayment,
        Action onViewClientAutoPaySchedules,
        Action onManageClientAutoPaySchedules,
        Action onViewClientDocuments,
        Action onAddClientDocuments,
        Action onDeleteClientDocuments,
        Action onViewClientFutureVisits,
        Action onViewClientBillingInformation,
        Action onEditClientBillingInformation,
        Action onManageClientLogins,
        Action onUnassignClientGiftCards,
        Action onIgnoreCancellationPolicy,
        Action onLaunchSignInScreen,
        Action onDeleteAndTerminateClientContracts,
        Action onReleaseContractDeposits,
        Action onAutoRenewAndSuspendContracts,
        Action onManageClassTests,
        Action onScheduleClassTests,
        Action onManageClientRequiredFields,
        Action onManageClientAlerts,
        Action onManageClientTypesAndClientIndexes,
        Action onManageClientReferralTypes,
        Action onManageClientRelationshipTypes,
        Action onManageClientGenders,
        Action onClientAcquisitionAndAnalyticsDashboards,
        Action onViewRetentionMarketingDashboard,
        Action onExportReports,
        Action onManageTaggedClients,
        Action onStaffPhoneBookReport,
        Action onScheduleAtAGlanceReportForAllStaff,
        Action onPersonalScheduleAtAGlanceReport,
        Action onAttendanceWithRevenueReport,
        Action onCancellationsReport,
        Action onPersonalCancellationsReport,
        Action onAccountBalancesReport,
        Action onBulkAutoPaySchedulingFromAccountBalancesReport,
        Action onEventInvoicesReport,
        Action onCashDrawerReportCurrentDate,
        Action onCashDrawerReportAnyDate,
        Action onDailyCloseoutReport,
        Action onSalesReports,
        Action onSalesBySupplierAndProductReports,
        Action onPromoteFeesReport,
        Action onGiftCardsReport,
        Action onInventoryReports,
        Action onMarketingReports,
        Action onAnalysisReports,
        Action onClientIndexesReports,
        Action onPayrollReportsForAllStaff,
        Action onPersonalPayrollReports,
        Action onStaffPerformanceReports,
        Action onOnlineMetricsReport,
        Action onRetentionManagementReport,
        Action onEntryLogsReport,
        Action onStaffActivityLogReport,
        Action onMembershipReport,
        Action onManageOnlineOrdersReport,
        Action onTasksReport,
        Action onClockSelfInAndOut,
        Action onClockOthersInAndOut,
        Action onAccessTimeclockReport,
        Action onManageTimeClocks,
        Action onManageTimeClockTasks,
        Action onManageContactLogTypes,
        Action onViewContactLogs,
        Action onAddContactLogs,
        Action onEditOtherStaffMemberContactLogs,
        Action onDeleteContactLogs,
        Action onContactLogAnalysisReport,
        Action onSalesForecastReport,
        Action onViewAllClients,
        Action onManageClientSalesReps,
        Action onCreateRetailTickets,
        Action onEditRetailTickets,
        Action onManageTaskAssignments,
        Action onMerchantAccountReports,
        Action onVoidCreditCardTransactions,
        Action onSettleCreditCardTransactions,
        Action onUseStoredCreditCards,
        Action onManageAutoPays,
        Action onViewPersonalReviews,
        Action onViewOthersReviews,
        Action onViewClientNamesOnReviewReport,
        Action onEmailClientsFromReviewReport,
        Action onFlagReviewForRemoval,
        Action onRespondPubliclyToReviews,
        Action onViewMyStatsCoachPortal,
        Action onManageMyStatsCoachPortal,
        Action<string> otherwise)
    {
        if (this == ManageClassAndEventDescriptions) onManageClassAndEventDescriptions();
        else if (this == ManageClassSchedules) onManageClassSchedules();
        else if (this == ScheduleFreeClassesAndEvents) onScheduleFreeClassesAndEvents();
        else if (this == ScheduleResourcesForClassesAndEvents) onScheduleResourcesForClassesAndEvents();
        else if (this == SubstituteClassAndEventTeachers) onSubstituteClassAndEventTeachers();
        else if (this == BulkEditClassSchedules) onBulkEditClassSchedules();
        else if (this == AddStaffMembers) onAddStaffMembers();
        else if (this == ManagePersonalInfoForStaff) onManagePersonalInfoForStaff();
        else if (this == ManageStaffSettings) onManageStaffSettings();
        else if (this == ManageStaffLogins) onManageStaffLogins();
        else if (this == ManageStaffSchedules) onManageStaffSchedules();
        else if (this == ManageStaffPayRates) onManageStaffPayRates();
        else if (this == AccessBusinessInformationScreen) onAccessBusinessInformationScreen();
        else if (this == AccessGeneralSetupOptionsScreen) onAccessGeneralSetupOptionsScreen();
        else if (this == AccessNewsEventsScreen) onAccessNewsEventsScreen();
        else if (this == ManageHolidays) onManageHolidays();
        else if (this == ClassAndEventOptionsScreen) onClassAndEventOptionsScreen();
        else if (this == AppointmentOptionsScreen) onAppointmentOptionsScreen();
        else if (this == AccessMediaManagementScreen) onAccessMediaManagementScreen();
        else if (this == AccessMembershipSetupScreen) onAccessMembershipSetupScreen();
        else if (this == ManagePaymentMethods) onManagePaymentMethods();
        else if (this == ManageRoomNumbers) onManageRoomNumbers();
        else if (this == AccessResourceManagementScreen) onAccessResourceManagementScreen();
        else if (this == AccessResourcesSchedulingTab) onAccessResourcesSchedulingTab();
        else if (this == AccessLinksScreen) onAccessLinksScreen();
        else if (this == BulkCancelClientReservations) onBulkCancelClientReservations();
        else if (this == FindDuplicateClients) onFindDuplicateClients();
        else if (this == MergeDuplicateClients) onMergeDuplicateClients();
        else if (this == ManageAutoEmails) onManageAutoEmails();
        else if (this == ManageRevenueCategoriesForServices) onManageRevenueCategoriesForServices();
        else if (this == ManageRevenueCategoriesForProducts) onManageRevenueCategoriesForProducts();
        else if (this == AccessActiveSessionTimesScreen) onAccessActiveSessionTimesScreen();
        else if (this == AccessClassSessionTypeScreens) onAccessClassSessionTypeScreens();
        else if (this == AccessServiceCategoriesScreen) onAccessServiceCategoriesScreen();
        else if (this == ManageSubscriberPricing) onManageSubscriberPricing();
        else if (this == AddIntroOffersOnAcquisitionDashboard) onAddIntroOffersOnAcquisitionDashboard();
        else if (this == ManageMindbodyNetworkSettings) onManageMindbodyNetworkSettings();
        else if (this == ManageProducts) onManageProducts();
        else if (this == ViewProductCost) onViewProductCost();
        else if (this == ManageMembershipSettingsForPricing) onManageMembershipSettingsForPricing();
        else if (this == ManagePromotionCodes) onManagePromotionCodes();
        else if (this == EditSales) onEditSales();
        else if (this == PrintProductBarcodes) onPrintProductBarcodes();
        else if (this == MakeSales) onMakeSales();
        else if (this == AddProductsOnRetailScreen) onAddProductsOnRetailScreen();
        else if (this == EditSaleDateOnRetailScreen) onEditSaleDateOnRetailScreen();
        else if (this == EditSalePriceCountOnRetailScreen) onEditSalePriceCountOnRetailScreen();
        else if (this == EditActivationDateOnRetailScreen) onEditActivationDateOnRetailScreen();
        else if (this == ApplyCustomDiscountsOnRetailScreen) onApplyCustomDiscountsOnRetailScreen();
        else if (this == PayForAnotherClientOnRetailScreen) onPayForAnotherClientOnRetailScreen();
        else if (this == VoidEditPastSales) onVoidEditPastSales();
        else if (this == RefundSales) onRefundSales();
        else if (this == RefundSalesToCreditCards) onRefundSalesToCreditCards();
        else if (this == LocationSwitching) onLocationSwitching();
        else if (this == PullReportsForAllLocations) onPullReportsForAllLocations();
        else if (this == LogInventory) onLogInventory();
        else if (this == AdjustInventory) onAdjustInventory();
        else if (this == TransferInventory) onTransferInventory();
        else if (this == ManagePurchaseOrders) onManagePurchaseOrders();
        else if (this == ManageLocationLocalization) onManageLocationLocalization();
        else if (this == ManagePermissionGroups) onManagePermissionGroups();
        else if (this == ManageConstantContactSettings) onManageConstantContactSettings();
        else if (this == AccessServicesPricingScreen) onAccessServicesPricingScreen();
        else if (this == ManageSemesters) onManageSemesters();
        else if (this == ManageRetentionMarketing) onManageRetentionMarketing();
        else if (this == ManageSubscriberSetupChecklist) onManageSubscriberSetupChecklist();
        else if (this == ViewClassAndEventReservations) onViewClassAndEventReservations();
        else if (this == BookClassesAndEvents) onBookClassesAndEvents();
        else if (this == BookClassesAndEventsInThePast) onBookClassesAndEventsInThePast();
        else if (this == BookClassesAndEventsWithoutPayment) onBookClassesAndEventsWithoutPayment();
        else if (this == CancelClassesAndEvents) onCancelClassesAndEvents();
        else if (this == ManageClassNotes) onManageClassNotes();
        else if (this == ViewAppointmentSchedule) onViewAppointmentSchedule();
        else if (this == ViewPersonalAppointmentSchedule) onViewPersonalAppointmentSchedule();
        else if (this == EditPersonalAppointmentSchedule) onEditPersonalAppointmentSchedule();
        else if (this == ViewAppointmentDetails) onViewAppointmentDetails();
        else if (this == ManageAppointmentRequests) onManageAppointmentRequests();
        else if (this == BookAppointmentsForOtherStaffMembers) onBookAppointmentsForOtherStaffMembers();
        else if (this == BookAppointmentsInThePast) onBookAppointmentsInThePast();
        else if (this == ChangeAppointmentDetails) onChangeAppointmentDetails();
        else if (this == UseAnyAppointmentAsAnAddon) onUseAnyAppointmentAsAnAddon();
        else if (this == ChangeAppointmentDuration) onChangeAppointmentDuration();
        else if (this == CancelAppointments) onCancelAppointments();
        else if (this == ApplyPaymentToAppointments) onApplyPaymentToAppointments();
        else if (this == CheckOutAppointments) onCheckOutAppointments();
        else if (this == OverrideAssignedPricing) onOverrideAssignedPricing();
        else if (this == ManageAppointmentColors) onManageAppointmentColors();
        else if (this == ViewAllLocationOnClientLookupScreen) onViewAllLocationOnClientLookupScreen();
        else if (this == AddClient) onAddClient();
        else if (this == ViewClientProfileScreen) onViewClientProfileScreen();
        else if (this == EditClientProfileScreen) onEditClientProfileScreen();
        else if (this == AssignClientIndexes) onAssignClientIndexes();
        else if (this == ManageClientSuspensions) onManageClientSuspensions();
        else if (this == ViewClientPastVisits) onViewClientPastVisits();
        else if (this == ViewClientAccountAndPurchaseHistory) onViewClientAccountAndPurchaseHistory();
        else if (this == EditClientServiceDurationAndAssignedVisits) onEditClientServiceDurationAndAssignedVisits();
        else if (this == EditClientServiceSessionCount) onEditClientServiceSessionCount();
        else if (this ==
            IgnoreServiceCategoriesWhenReassigningPayment) onIgnoreServiceCategoriesWhenReassigningPayment();
        else if (this == ViewClientAutoPaySchedules) onViewClientAutoPaySchedules();
        else if (this == ManageClientAutoPaySchedules) onManageClientAutoPaySchedules();
        else if (this == ViewClientDocuments) onViewClientDocuments();
        else if (this == AddClientDocuments) onAddClientDocuments();
        else if (this == DeleteClientDocuments) onDeleteClientDocuments();
        else if (this == ViewClientFutureVisits) onViewClientFutureVisits();
        else if (this == ViewClientBillingInformation) onViewClientBillingInformation();
        else if (this == EditClientBillingInformation) onEditClientBillingInformation();
        else if (this == ManageClientLogins) onManageClientLogins();
        else if (this == UnassignClientGiftCards) onUnassignClientGiftCards();
        else if (this == IgnoreCancellationPolicy) onIgnoreCancellationPolicy();
        else if (this == LaunchSignInScreen) onLaunchSignInScreen();
        else if (this == DeleteAndTerminateClientContracts) onDeleteAndTerminateClientContracts();
        else if (this == ReleaseContractDeposits) onReleaseContractDeposits();
        else if (this == AutoRenewAndSuspendContracts) onAutoRenewAndSuspendContracts();
        else if (this == ManageClassTests) onManageClassTests();
        else if (this == ScheduleClassTests) onScheduleClassTests();
        else if (this == ManageClientRequiredFields) onManageClientRequiredFields();
        else if (this == ManageClientAlerts) onManageClientAlerts();
        else if (this == ManageClientTypesAndClientIndexes) onManageClientTypesAndClientIndexes();
        else if (this == ManageClientReferralTypes) onManageClientReferralTypes();
        else if (this == ManageClientRelationshipTypes) onManageClientRelationshipTypes();
        else if (this == ManageClientGenders) onManageClientGenders();
        else if (this == ClientAcquisitionAndAnalyticsDashboards) onClientAcquisitionAndAnalyticsDashboards();
        else if (this == ViewRetentionMarketingDashboard) onViewRetentionMarketingDashboard();
        else if (this == ExportReports) onExportReports();
        else if (this == ManageTaggedClients) onManageTaggedClients();
        else if (this == StaffPhoneBookReport) onStaffPhoneBookReport();
        else if (this == ScheduleAtAGlanceReportForAllStaff) onScheduleAtAGlanceReportForAllStaff();
        else if (this == PersonalScheduleAtAGlanceReport) onPersonalScheduleAtAGlanceReport();
        else if (this == AttendanceWithRevenueReport) onAttendanceWithRevenueReport();
        else if (this == CancellationsReport) onCancellationsReport();
        else if (this == PersonalCancellationsReport) onPersonalCancellationsReport();
        else if (this == AccountBalancesReport) onAccountBalancesReport();
        else if (this ==
            BulkAutoPaySchedulingFromAccountBalancesReport) onBulkAutoPaySchedulingFromAccountBalancesReport();
        else if (this == EventInvoicesReport) onEventInvoicesReport();
        else if (this == CashDrawerReportCurrentDate) onCashDrawerReportCurrentDate();
        else if (this == CashDrawerReportAnyDate) onCashDrawerReportAnyDate();
        else if (this == DailyCloseoutReport) onDailyCloseoutReport();
        else if (this == SalesReports) onSalesReports();
        else if (this == SalesBySupplierAndProductReports) onSalesBySupplierAndProductReports();
        else if (this == PromoteFeesReport) onPromoteFeesReport();
        else if (this == GiftCardsReport) onGiftCardsReport();
        else if (this == InventoryReports) onInventoryReports();
        else if (this == MarketingReports) onMarketingReports();
        else if (this == AnalysisReports) onAnalysisReports();
        else if (this == ClientIndexesReports) onClientIndexesReports();
        else if (this == PayrollReportsForAllStaff) onPayrollReportsForAllStaff();
        else if (this == PersonalPayrollReports) onPersonalPayrollReports();
        else if (this == StaffPerformanceReports) onStaffPerformanceReports();
        else if (this == OnlineMetricsReport) onOnlineMetricsReport();
        else if (this == RetentionManagementReport) onRetentionManagementReport();
        else if (this == EntryLogsReport) onEntryLogsReport();
        else if (this == StaffActivityLogReport) onStaffActivityLogReport();
        else if (this == MembershipReport) onMembershipReport();
        else if (this == ManageOnlineOrdersReport) onManageOnlineOrdersReport();
        else if (this == TasksReport) onTasksReport();
        else if (this == ClockSelfInAndOut) onClockSelfInAndOut();
        else if (this == ClockOthersInAndOut) onClockOthersInAndOut();
        else if (this == AccessTimeclockReport) onAccessTimeclockReport();
        else if (this == ManageTimeClocks) onManageTimeClocks();
        else if (this == ManageTimeClockTasks) onManageTimeClockTasks();
        else if (this == ManageContactLogTypes) onManageContactLogTypes();
        else if (this == ViewContactLogs) onViewContactLogs();
        else if (this == AddContactLogs) onAddContactLogs();
        else if (this == EditOtherStaffMemberContactLogs) onEditOtherStaffMemberContactLogs();
        else if (this == DeleteContactLogs) onDeleteContactLogs();
        else if (this == ContactLogAnalysisReport) onContactLogAnalysisReport();
        else if (this == SalesForecastReport) onSalesForecastReport();
        else if (this == ViewAllClients) onViewAllClients();
        else if (this == ManageClientSalesReps) onManageClientSalesReps();
        else if (this == CreateRetailTickets) onCreateRetailTickets();
        else if (this == EditRetailTickets) onEditRetailTickets();
        else if (this == ManageTaskAssignments) onManageTaskAssignments();
        else if (this == MerchantAccountReports) onMerchantAccountReports();
        else if (this == VoidCreditCardTransactions) onVoidCreditCardTransactions();
        else if (this == SettleCreditCardTransactions) onSettleCreditCardTransactions();
        else if (this == UseStoredCreditCards) onUseStoredCreditCards();
        else if (this == ManageAutoPays) onManageAutoPays();
        else if (this == ViewPersonalReviews) onViewPersonalReviews();
        else if (this == ViewOthersReviews) onViewOthersReviews();
        else if (this == ViewClientNamesOnReviewReport) onViewClientNamesOnReviewReport();
        else if (this == EmailClientsFromReviewReport) onEmailClientsFromReviewReport();
        else if (this == FlagReviewForRemoval) onFlagReviewForRemoval();
        else if (this == RespondPubliclyToReviews) onRespondPubliclyToReviews();
        else if (this == ViewMyStatsCoachPortal) onViewMyStatsCoachPortal();
        else if (this == ManageMyStatsCoachPortal) onManageMyStatsCoachPortal();
        else otherwise(Value);
    }
}
