namespace AssetManagementWebApi.Constants
{
    public static class Constant
    {
        // =========================
        // Roles
        // =========================
        public const string Admin = "Admin";
        public const string Employee = "Employee";


        // =========================
        // Asset Messages
        // =========================
        public const string AssetNotFound = "Asset not found.";
        public const string AssetNotAvailable = "Asset is not available.";
        public const string InvalidAssetId = "Invalid asset ID.";
        public const string InvalidAssetType = "Invalid asset type.";
        public const string AssignedAssetCannotBeDeleted =
            "Assigned asset cannot be deleted.";


        // =========================
        // User Messages
        // =========================
        public const string UserNotFound = "User not found.";
        public const string UserAlreadyExists = "User already exists.";
        public const string InvalidUserIdentity = "Invalid user identity.";


        // =========================
        // Authentication Messages
        // =========================
        public const string InvalidCredentials =
            "Invalid email or password.";


        // =========================
        // Request Messages
        // =========================
        public const string RequestNotFound = "Request not found.";
        public const string RequestAlreadyProcessed =
            "Request has already been processed.";

        public const string AlreadyRequested =
            "You have already requested this asset.";

        public const string AssetNoLongerAvailable =
            "Asset is no longer available.";

        public const string AssetRequestCreated =
            "Asset request created successfully.";

        public const string AssetRequestApproved =
            "Asset request approved and asset assigned successfully.";

        public const string AssetRequestRejected =
            "Asset request rejected successfully.";

        public const string InvalidRequestId =
            "Invalid request ID.";


        // =========================
        // Assignment Messages
        // =========================
        public const string AssetAssigned =
            "Asset assigned successfully.";

        public const string AssetUnassigned =
            "Asset unassigned successfully.";

        public const string AssetNotAssigned =
            "Asset is not assigned.";


        // =========================
        // General Messages
        // =========================
        public const string AssetCreated =
            "Asset created successfully.";

        public const string AssetUpdated =
            "Asset updated successfully.";

        public const string SomethingWentWrong =
            "Something went wrong.";

        public const string UnexpectedError =
            "An unexpected error occurred.";

        public const string SearchRequired =
            "Search value is required.";
    }
}