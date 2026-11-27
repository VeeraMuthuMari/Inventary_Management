namespace Inventory.Core.Enums;

public enum RecordStatus { Inactive = 0, Active = 1, Deleted = 2 }
public enum DocumentStatus { Draft = 0, Submitted = 1, Approved = 2, Rejected = 3, Posted = 4, Cancelled = 5 }
public enum PaymentStatus { Pending = 0, PartiallyPaid = 1, Paid = 2, Overdue = 3, Cancelled = 4 }
public enum TransactionStatus { Pending = 0, Posted = 1, Reversed = 2, Cancelled = 3 }
public enum UserStatus { Inactive = 0, Active = 1, Locked = 2, Disabled = 3 }
public enum ApprovalStatus { Pending = 0, Approved = 1, Rejected = 2, Returned = 3 }
