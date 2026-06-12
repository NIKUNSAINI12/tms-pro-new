USE MKFoods23;
GO

BEGIN TRANSACTION;

-- 1. Calculate new DrsId and DrsNo
DECLARE @NewDrsId BIGINT;
SELECT @NewDrsId = ISNULL(MAX(DrsId), 0) + 1 FROM CL_Drs_Header;

DECLARE @NewDrsNo NVARCHAR(50);
SET @NewDrsNo = 'DRS/GGN_/2627/' + RIGHT('0000000' + CAST(@NewDrsId AS VARCHAR(10)), 7);

-- Insert Header
INSERT INTO CL_Drs_Header (
    DrsId, DrsNo, DrsDate, ManualDrsNo, LocationId, IsBookedByBa, BookedBy, IsAdhoc, ContractId, VendorId, VendorName, SupplierName, SupplierMobileNo, TripsheetId, VehicleId, VehicleNo, VehicleTypeId, FtlTypeId, RegistrationDate, EngineNo, ChassisNo, RcBookNo, InsuranceValidityDate, FitnessValidityDate, PermitValidityDate, FirstDriverName, FirstDriverMobileNo, FirstDriverLicenseNo, FirstDriverLicenseIssueBy, FirstDriverLicenseValidityDate, SecondDriverName, SecondDriverMobileNo, SecondDriverLicenseNo, SecondDriverLicenseIssueBy, SecondDriverLicenseValidityDate, StartKm, EndKm, OutgoingRemark, IsOverLoaded, OverLoadedReasonId, WeightLoaded, CapacityUtilization, TotalDocket, TotalPackages, TotalActualWeight, ContractAmount, BalanceLocationId, AdvanceAmount, AdvanceLocationId, FinacialStatus, IsCancel, CancelDate, CancelReason, EntryBy, EntryDate, CompanyId, IsUpdated, UpdateBy, UpdateDate, OtherAmount, CancelBy, EwayBillNo, EwayBillIssueDate, EwayBillExpiryDate, TransportModeId, FromCityId, ToCityId, LocationUpdatedBy, LocationUpdatedDate, IsOutCapacity, UndeliveredDate, UndeliveredReason, IsMultiAdvApply, isLabourBilling, TotalLabourAmount, PanNo, DrsCloseRemarks, IsAdvancePaymentDone, FEUserId
)
SELECT 
    @NewDrsId, @NewDrsNo, GETDATE(), '', LocationId, IsBookedByBa, BookedBy, IsAdhoc, ContractId, VendorId, VendorName, SupplierName, SupplierMobileNo, TripsheetId, VehicleId, VehicleNo, VehicleTypeId, FtlTypeId, RegistrationDate, EngineNo, ChassisNo, RcBookNo, InsuranceValidityDate, FitnessValidityDate, PermitValidityDate, FirstDriverName, FirstDriverMobileNo, FirstDriverLicenseNo, FirstDriverLicenseIssueBy, FirstDriverLicenseValidityDate, SecondDriverName, SecondDriverMobileNo, SecondDriverLicenseNo, SecondDriverLicenseIssueBy, SecondDriverLicenseValidityDate, StartKm, EndKm, 'Test DRS with same-address dockets', IsOverLoaded, OverLoadedReasonId, WeightLoaded, CapacityUtilization, 5, 50, 500.00, ContractAmount, BalanceLocationId, AdvanceAmount, AdvanceLocationId, FinacialStatus, IsCancel, CancelDate, CancelReason, EntryBy, GETDATE(), CompanyId, IsUpdated, UpdateBy, UpdateDate, OtherAmount, CancelBy, EwayBillNo, EwayBillIssueDate, EwayBillExpiryDate, TransportModeId, FromCityId, ToCityId, LocationUpdatedBy, LocationUpdatedDate, IsOutCapacity, UndeliveredDate, UndeliveredReason, IsMultiAdvApply, isLabourBilling, TotalLabourAmount, PanNo, DrsCloseRemarks, IsAdvancePaymentDone, FEUserId
FROM CL_Drs_Header
WHERE DrsId = 28;

-- 2. Insert Dockets and Details
DECLARE @BaseDocketId BIGINT;
SELECT @BaseDocketId = ISNULL(MAX(DocketId), 0) FROM CL_Docket;

-- Docket 1: Test Store A (Sector 56)
INSERT INTO CL_Docket (
    DocketId, DocketNo, DocketDate, FromLocationId, ToLocationId, FromCityId, ToCityId, TransportModeId, PaybasId, Edd, Packages, ActualWeight, ChargedWeight, BusinessTypeId, ServiceTypeId, BillLocationId, CustomerReferenceNo, EntryBy, EntryDate, IsCancel, CompanyId, CancelDate, CancelReason, CancelBy, IsTpl, CustomerDocketNo, IsOld, DocketType, isBABilled, StatusId, IsClosed, isBADeliveryBilled, isBADoorDeliveryBilled, IsQuickEntry, FromPinCode, ToPinCode, ToLocationSelectionCityId
)
SELECT 
    @BaseDocketId + 1, 'DK-TEST-1001', GETDATE(), FromLocationId, ToLocationId, FromCityId, ToCityId, TransportModeId, PaybasId, DATEADD(day, 5, GETDATE()), 10, 100.00, 100.00, BusinessTypeId, ServiceTypeId, BillLocationId, CustomerReferenceNo, EntryBy, GETDATE(), IsCancel, CompanyId, CancelDate, CancelReason, CancelBy, IsTpl, CustomerDocketNo, IsOld, DocketType, isBABilled, StatusId, IsClosed, isBADeliveryBilled, isBADoorDeliveryBilled, IsQuickEntry, FromPinCode, ToPinCode, ToLocationSelectionCityId
FROM CL_Docket
WHERE DocketId = 2292;

INSERT INTO CL_Docket_Detail (
    DocketId, ConsignorId, ConsigneeId, ConsignorName, ConsigneeName, ConsigneeAddress1, ConsigneeAddress2, ConsigneeCityId, ConsigneePincode, ConsigneeMobileNo, ConsigneeLatitude, ConsigneeLongitude
)
SELECT 
    @BaseDocketId + 1, ConsignorId, ConsigneeId, ConsignorName, 'Test Store A', 'Sector 56, Gurgaon', '', ConsigneeCityId, '122003', '9876543210', '28.4312', '77.0853'
FROM CL_Docket_Detail
WHERE DocketId = 2292;

INSERT INTO CL_Drs_Detail (
    DrsId, DocketId, DocketSuffix, IsDelivered, DeliveryDate, DeliveryTime, ArrivedPackages, DeliveredPackages, DeliveryPersonName, PartDeliveryReasonId, LateDeliveryReasonId, UndeliveredReasonId, Remark, isLabourBill, LabourAmount, IsRTO, ScanPkt, IsClosed, PendingAmount, AmountCollected, UpdateSource
)
VALUES (
    @NewDrsId, @BaseDocketId + 1, 'A', 0, NULL, NULL, 10, NULL, NULL, 0, 0, 0, '', 0, 0.00, 0, NULL, 0, 0.00, 0.00, 'MOBILE APP'
);


-- Docket 2: Test Store B (Same location as Docket 1)
INSERT INTO CL_Docket (
    DocketId, DocketNo, DocketDate, FromLocationId, ToLocationId, FromCityId, ToCityId, TransportModeId, PaybasId, Edd, Packages, ActualWeight, ChargedWeight, BusinessTypeId, ServiceTypeId, BillLocationId, CustomerReferenceNo, EntryBy, EntryDate, IsCancel, CompanyId, CancelDate, CancelReason, CancelBy, IsTpl, CustomerDocketNo, IsOld, DocketType, isBABilled, StatusId, IsClosed, isBADeliveryBilled, isBADoorDeliveryBilled, IsQuickEntry, FromPinCode, ToPinCode, ToLocationSelectionCityId
)
SELECT 
    @BaseDocketId + 2, 'DK-TEST-1002', GETDATE(), FromLocationId, ToLocationId, FromCityId, ToCityId, TransportModeId, PaybasId, DATEADD(day, 5, GETDATE()), 10, 100.00, 100.00, BusinessTypeId, ServiceTypeId, BillLocationId, CustomerReferenceNo, EntryBy, GETDATE(), IsCancel, CompanyId, CancelDate, CancelReason, CancelBy, IsTpl, CustomerDocketNo, IsOld, DocketType, isBABilled, StatusId, IsClosed, isBADeliveryBilled, isBADoorDeliveryBilled, IsQuickEntry, FromPinCode, ToPinCode, ToLocationSelectionCityId
FROM CL_Docket
WHERE DocketId = 2292;

INSERT INTO CL_Docket_Detail (
    DocketId, ConsignorId, ConsigneeId, ConsignorName, ConsigneeName, ConsigneeAddress1, ConsigneeAddress2, ConsigneeCityId, ConsigneePincode, ConsigneeMobileNo, ConsigneeLatitude, ConsigneeLongitude
)
SELECT 
    @BaseDocketId + 2, ConsignorId, ConsigneeId, ConsignorName, 'Test Store B', 'Sector 56, Gurgaon', '', ConsigneeCityId, '122003', '9876543210', '28.4312', '77.0853'
FROM CL_Docket_Detail
WHERE DocketId = 2292;

INSERT INTO CL_Drs_Detail (
    DrsId, DocketId, DocketSuffix, IsDelivered, DeliveryDate, DeliveryTime, ArrivedPackages, DeliveredPackages, DeliveryPersonName, PartDeliveryReasonId, LateDeliveryReasonId, UndeliveredReasonId, Remark, isLabourBill, LabourAmount, IsRTO, ScanPkt, IsClosed, PendingAmount, AmountCollected, UpdateSource
)
VALUES (
    @NewDrsId, @BaseDocketId + 2, 'A', 0, NULL, NULL, 10, NULL, NULL, 0, 0, 0, '', 0, 0.00, 0, NULL, 0, 0.00, 0.00, 'MOBILE APP'
);


-- Docket 3: Test Store C (Same location as Docket 1)
INSERT INTO CL_Docket (
    DocketId, DocketNo, DocketDate, FromLocationId, ToLocationId, FromCityId, ToCityId, TransportModeId, PaybasId, Edd, Packages, ActualWeight, ChargedWeight, BusinessTypeId, ServiceTypeId, BillLocationId, CustomerReferenceNo, EntryBy, EntryDate, IsCancel, CompanyId, CancelDate, CancelReason, CancelBy, IsTpl, CustomerDocketNo, IsOld, DocketType, isBABilled, StatusId, IsClosed, isBADeliveryBilled, isBADoorDeliveryBilled, IsQuickEntry, FromPinCode, ToPinCode, ToLocationSelectionCityId
)
SELECT 
    @BaseDocketId + 3, 'DK-TEST-1003', GETDATE(), FromLocationId, ToLocationId, FromCityId, ToCityId, TransportModeId, PaybasId, DATEADD(day, 5, GETDATE()), 10, 100.00, 100.00, BusinessTypeId, ServiceTypeId, BillLocationId, CustomerReferenceNo, EntryBy, GETDATE(), IsCancel, CompanyId, CancelDate, CancelReason, CancelBy, IsTpl, CustomerDocketNo, IsOld, DocketType, isBABilled, StatusId, IsClosed, isBADeliveryBilled, isBADoorDeliveryBilled, IsQuickEntry, FromPinCode, ToPinCode, ToLocationSelectionCityId
FROM CL_Docket
WHERE DocketId = 2292;

INSERT INTO CL_Docket_Detail (
    DocketId, ConsignorId, ConsigneeId, ConsignorName, ConsigneeName, ConsigneeAddress1, ConsigneeAddress2, ConsigneeCityId, ConsigneePincode, ConsigneeMobileNo, ConsigneeLatitude, ConsigneeLongitude
)
SELECT 
    @BaseDocketId + 3, ConsignorId, ConsigneeId, ConsignorName, 'Test Store C', 'Sector 56, Gurgaon', '', ConsigneeCityId, '122003', '9876543210', '28.4312', '77.0853'
FROM CL_Docket_Detail
WHERE DocketId = 2292;

INSERT INTO CL_Drs_Detail (
    DrsId, DocketId, DocketSuffix, IsDelivered, DeliveryDate, DeliveryTime, ArrivedPackages, DeliveredPackages, DeliveryPersonName, PartDeliveryReasonId, LateDeliveryReasonId, UndeliveredReasonId, Remark, isLabourBill, LabourAmount, IsRTO, ScanPkt, IsClosed, PendingAmount, AmountCollected, UpdateSource
)
VALUES (
    @NewDrsId, @BaseDocketId + 3, 'A', 0, NULL, NULL, 10, NULL, NULL, 0, 0, 0, '', 0, 0.00, 0, NULL, 0, 0.00, 0.00, 'MOBILE APP'
);


-- Docket 4: Office D (Sector 29)
INSERT INTO CL_Docket (
    DocketId, DocketNo, DocketDate, FromLocationId, ToLocationId, FromCityId, ToCityId, TransportModeId, PaybasId, Edd, Packages, ActualWeight, ChargedWeight, BusinessTypeId, ServiceTypeId, BillLocationId, CustomerReferenceNo, EntryBy, EntryDate, IsCancel, CompanyId, CancelDate, CancelReason, CancelBy, IsTpl, CustomerDocketNo, IsOld, DocketType, isBABilled, StatusId, IsClosed, isBADeliveryBilled, isBADoorDeliveryBilled, IsQuickEntry, FromPinCode, ToPinCode, ToLocationSelectionCityId
)
SELECT 
    @BaseDocketId + 4, 'DK-TEST-1004', GETDATE(), FromLocationId, ToLocationId, FromCityId, ToCityId, TransportModeId, PaybasId, DATEADD(day, 5, GETDATE()), 10, 100.00, 100.00, BusinessTypeId, ServiceTypeId, BillLocationId, CustomerReferenceNo, EntryBy, GETDATE(), IsCancel, CompanyId, CancelDate, CancelReason, CancelBy, IsTpl, CustomerDocketNo, IsOld, DocketType, isBABilled, StatusId, IsClosed, isBADeliveryBilled, isBADoorDeliveryBilled, IsQuickEntry, FromPinCode, ToPinCode, ToLocationSelectionCityId
FROM CL_Docket
WHERE DocketId = 2292;

INSERT INTO CL_Docket_Detail (
    DocketId, ConsignorId, ConsigneeId, ConsignorName, ConsigneeName, ConsigneeAddress1, ConsigneeAddress2, ConsigneeCityId, ConsigneePincode, ConsigneeMobileNo, ConsigneeLatitude, ConsigneeLongitude
)
SELECT 
    @BaseDocketId + 4, ConsignorId, ConsigneeId, ConsignorName, 'Office D', 'Sector 29, Gurgaon', '', ConsigneeCityId, '122001', '9876543211', '28.4682', '77.0620'
FROM CL_Docket_Detail
WHERE DocketId = 2292;

INSERT INTO CL_Drs_Detail (
    DrsId, DocketId, DocketSuffix, IsDelivered, DeliveryDate, DeliveryTime, ArrivedPackages, DeliveredPackages, DeliveryPersonName, PartDeliveryReasonId, LateDeliveryReasonId, UndeliveredReasonId, Remark, isLabourBill, LabourAmount, IsRTO, ScanPkt, IsClosed, PendingAmount, AmountCollected, UpdateSource
)
VALUES (
    @NewDrsId, @BaseDocketId + 4, 'A', 0, NULL, NULL, 10, NULL, NULL, 0, 0, 0, '', 0, 0.00, 0, NULL, 0, 0.00, 0.00, 'MOBILE APP'
);


-- Docket 5: Warehouse E (DLF Phase 3)
INSERT INTO CL_Docket (
    DocketId, DocketNo, DocketDate, FromLocationId, ToLocationId, FromCityId, ToCityId, TransportModeId, PaybasId, Edd, Packages, ActualWeight, ChargedWeight, BusinessTypeId, ServiceTypeId, BillLocationId, CustomerReferenceNo, EntryBy, EntryDate, IsCancel, CompanyId, CancelDate, CancelReason, CancelBy, IsTpl, CustomerDocketNo, IsOld, DocketType, isBABilled, StatusId, IsClosed, isBADeliveryBilled, isBADoorDeliveryBilled, IsQuickEntry, FromPinCode, ToPinCode, ToLocationSelectionCityId
)
SELECT 
    @BaseDocketId + 5, 'DK-TEST-1005', GETDATE(), FromLocationId, ToLocationId, FromCityId, ToCityId, TransportModeId, PaybasId, DATEADD(day, 5, GETDATE()), 10, 100.00, 100.00, BusinessTypeId, ServiceTypeId, BillLocationId, CustomerReferenceNo, EntryBy, GETDATE(), IsCancel, CompanyId, CancelDate, CancelReason, CancelBy, IsTpl, CustomerDocketNo, IsOld, DocketType, isBABilled, StatusId, IsClosed, isBADeliveryBilled, isBADoorDeliveryBilled, IsQuickEntry, FromPinCode, ToPinCode, ToLocationSelectionCityId
FROM CL_Docket
WHERE DocketId = 2292;

INSERT INTO CL_Docket_Detail (
    DocketId, ConsignorId, ConsigneeId, ConsignorName, ConsigneeName, ConsigneeAddress1, ConsigneeAddress2, ConsigneeCityId, ConsigneePincode, ConsigneeMobileNo, ConsigneeLatitude, ConsigneeLongitude
)
SELECT 
    @BaseDocketId + 5, ConsignorId, ConsigneeId, ConsignorName, 'Warehouse E', 'DLF Phase 3, Gurgaon', '', ConsigneeCityId, '122002', '9876543212', '28.4907', '77.0906'
FROM CL_Docket_Detail
WHERE DocketId = 2292;

INSERT INTO CL_Drs_Detail (
    DrsId, DocketId, DocketSuffix, IsDelivered, DeliveryDate, DeliveryTime, ArrivedPackages, DeliveredPackages, DeliveryPersonName, PartDeliveryReasonId, LateDeliveryReasonId, UndeliveredReasonId, Remark, isLabourBill, LabourAmount, IsRTO, ScanPkt, IsClosed, PendingAmount, AmountCollected, UpdateSource
)
VALUES (
    @NewDrsId, @BaseDocketId + 5, 'A', 0, NULL, NULL, 10, NULL, NULL, 0, 0, 0, '', 0, 0.00, 0, NULL, 0, 0.00, 0.00, 'MOBILE APP'
);

COMMIT TRANSACTION;

-- Output the results
SELECT DrsId, DrsNo FROM CL_Drs_Header WHERE DrsId = @NewDrsId;
SELECT DocketId, DocketNo FROM CL_Docket WHERE DocketId > @BaseDocketId;
GO
