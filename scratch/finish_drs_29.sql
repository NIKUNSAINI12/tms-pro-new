USE MKFoods23;
GO

BEGIN TRANSACTION;

-- 1. Insert into CL_Docket_Summary
INSERT INTO CL_Docket_Summary (
    DocketId, DocketSuffix, ToLocationId, Packages, ActualWeight, ChargedWeight, LoadingSheetStatus, ManifestStatus, PrsStatus, DeliveryDate, IsDelivered, ArrivalPackages, DeliveredPackages, UnderDrs, CurrentLocationId, ArrivalDate, DocketStatus, StockType, ArrivalWeight, DeliveryPersonName, LateDeliveryReasonId, StockUpdateDate, StockTypeId, IsSepd, Remarks, FlowTypeId, DeliveryProcessId, TripsheetStatus, ThcStatus, StatusId, IsTransit, IsHold, IsDaccUpdated, IsAvailableForDRS, IsTransfered, DeliveryStatus, ReceiverType, PartDeliveryReasonId, UndeliveredReasonId, IsRTO
)
SELECT 2303, 'A', ToLocationId, Packages, ActualWeight, ChargedWeight, LoadingSheetStatus, ManifestStatus, PrsStatus, NULL, 0, ArrivalPackages, 0, 1, CurrentLocationId, ArrivalDate, 'In Stock', StockType, ArrivalWeight, NULL, NULL, NULL, StockTypeId, IsSepd, Remarks, FlowTypeId, DeliveryProcessId, TripsheetStatus, ThcStatus, 1, IsTransit, IsHold, IsDaccUpdated, 0, IsTransfered, DeliveryStatus, ReceiverType, 0, 0, IsRTO
FROM CL_Docket_Summary WHERE DocketId = 2292;

INSERT INTO CL_Docket_Summary (
    DocketId, DocketSuffix, ToLocationId, Packages, ActualWeight, ChargedWeight, LoadingSheetStatus, ManifestStatus, PrsStatus, DeliveryDate, IsDelivered, ArrivalPackages, DeliveredPackages, UnderDrs, CurrentLocationId, ArrivalDate, DocketStatus, StockType, ArrivalWeight, DeliveryPersonName, LateDeliveryReasonId, StockUpdateDate, StockTypeId, IsSepd, Remarks, FlowTypeId, DeliveryProcessId, TripsheetStatus, ThcStatus, StatusId, IsTransit, IsHold, IsDaccUpdated, IsAvailableForDRS, IsTransfered, DeliveryStatus, ReceiverType, PartDeliveryReasonId, UndeliveredReasonId, IsRTO
)
SELECT 2304, 'A', ToLocationId, Packages, ActualWeight, ChargedWeight, LoadingSheetStatus, ManifestStatus, PrsStatus, NULL, 0, ArrivalPackages, 0, 1, CurrentLocationId, ArrivalDate, 'In Stock', StockType, ArrivalWeight, NULL, NULL, NULL, StockTypeId, IsSepd, Remarks, FlowTypeId, DeliveryProcessId, TripsheetStatus, ThcStatus, 1, IsTransit, IsHold, IsDaccUpdated, 0, IsTransfered, DeliveryStatus, ReceiverType, 0, 0, IsRTO
FROM CL_Docket_Summary WHERE DocketId = 2292;

INSERT INTO CL_Docket_Summary (
    DocketId, DocketSuffix, ToLocationId, Packages, ActualWeight, ChargedWeight, LoadingSheetStatus, ManifestStatus, PrsStatus, DeliveryDate, IsDelivered, ArrivalPackages, DeliveredPackages, UnderDrs, CurrentLocationId, ArrivalDate, DocketStatus, StockType, ArrivalWeight, DeliveryPersonName, LateDeliveryReasonId, StockUpdateDate, StockTypeId, IsSepd, Remarks, FlowTypeId, DeliveryProcessId, TripsheetStatus, ThcStatus, StatusId, IsTransit, IsHold, IsDaccUpdated, IsAvailableForDRS, IsTransfered, DeliveryStatus, ReceiverType, PartDeliveryReasonId, UndeliveredReasonId, IsRTO
)
SELECT 2305, 'A', ToLocationId, Packages, ActualWeight, ChargedWeight, LoadingSheetStatus, ManifestStatus, PrsStatus, NULL, 0, ArrivalPackages, 0, 1, CurrentLocationId, ArrivalDate, 'In Stock', StockType, ArrivalWeight, NULL, NULL, NULL, StockTypeId, IsSepd, Remarks, FlowTypeId, DeliveryProcessId, TripsheetStatus, ThcStatus, 1, IsTransit, IsHold, IsDaccUpdated, 0, IsTransfered, DeliveryStatus, ReceiverType, 0, 0, IsRTO
FROM CL_Docket_Summary WHERE DocketId = 2292;

INSERT INTO CL_Docket_Summary (
    DocketId, DocketSuffix, ToLocationId, Packages, ActualWeight, ChargedWeight, LoadingSheetStatus, ManifestStatus, PrsStatus, DeliveryDate, IsDelivered, ArrivalPackages, DeliveredPackages, UnderDrs, CurrentLocationId, ArrivalDate, DocketStatus, StockType, ArrivalWeight, DeliveryPersonName, LateDeliveryReasonId, StockUpdateDate, StockTypeId, IsSepd, Remarks, FlowTypeId, DeliveryProcessId, TripsheetStatus, ThcStatus, StatusId, IsTransit, IsHold, IsDaccUpdated, IsAvailableForDRS, IsTransfered, DeliveryStatus, ReceiverType, PartDeliveryReasonId, UndeliveredReasonId, IsRTO
)
SELECT 2306, 'A', ToLocationId, Packages, ActualWeight, ChargedWeight, LoadingSheetStatus, ManifestStatus, PrsStatus, NULL, 0, ArrivalPackages, 0, 1, CurrentLocationId, ArrivalDate, 'In Stock', StockType, ArrivalWeight, NULL, NULL, NULL, StockTypeId, IsSepd, Remarks, FlowTypeId, DeliveryProcessId, TripsheetStatus, ThcStatus, 1, IsTransit, IsHold, IsDaccUpdated, 0, IsTransfered, DeliveryStatus, ReceiverType, 0, 0, IsRTO
FROM CL_Docket_Summary WHERE DocketId = 2292;

INSERT INTO CL_Docket_Summary (
    DocketId, DocketSuffix, ToLocationId, Packages, ActualWeight, ChargedWeight, LoadingSheetStatus, ManifestStatus, PrsStatus, DeliveryDate, IsDelivered, ArrivalPackages, DeliveredPackages, UnderDrs, CurrentLocationId, ArrivalDate, DocketStatus, StockType, ArrivalWeight, DeliveryPersonName, LateDeliveryReasonId, StockUpdateDate, StockTypeId, IsSepd, Remarks, FlowTypeId, DeliveryProcessId, TripsheetStatus, ThcStatus, StatusId, IsTransit, IsHold, IsDaccUpdated, IsAvailableForDRS, IsTransfered, DeliveryStatus, ReceiverType, PartDeliveryReasonId, UndeliveredReasonId, IsRTO
)
SELECT 2307, 'A', ToLocationId, Packages, ActualWeight, ChargedWeight, LoadingSheetStatus, ManifestStatus, PrsStatus, NULL, 0, ArrivalPackages, 0, 1, CurrentLocationId, ArrivalDate, 'In Stock', StockType, ArrivalWeight, NULL, NULL, NULL, StockTypeId, IsSepd, Remarks, FlowTypeId, DeliveryProcessId, TripsheetStatus, ThcStatus, 1, IsTransit, IsHold, IsDaccUpdated, 0, IsTransfered, DeliveryStatus, ReceiverType, 0, 0, IsRTO
FROM CL_Docket_Summary WHERE DocketId = 2292;


-- 2. Insert into CL_Drs_Detail
INSERT INTO CL_Drs_Detail (
    DrsId, DocketId, DocketSuffix, IsDelivered, DeliveryDate, DeliveryTime, ArrivedPackages, DeliveredPackages, DeliveryPersonName, PartDeliveryReasonId, LateDeliveryReasonId, UndeliveredReasonId, Remark, isLabourBill, LabourAmount, IsRTO, ScanPkt, IsClosed, PendingAmount, AmountCollected, UpdateSource
) VALUES 
(29, 2303, 'A', 0, NULL, NULL, 10, 0, NULL, 0, 0, 0, '', 0, 0.00, 0, NULL, 0, 0.00, 0.00, 'MOBILE APP'),
(29, 2304, 'A', 0, NULL, NULL, 10, 0, NULL, 0, 0, 0, '', 0, 0.00, 0, NULL, 0, 0.00, 0.00, 'MOBILE APP'),
(29, 2305, 'A', 0, NULL, NULL, 10, 0, NULL, 0, 0, 0, '', 0, 0.00, 0, NULL, 0, 0.00, 0.00, 'MOBILE APP'),
(29, 2306, 'A', 0, NULL, NULL, 10, 0, NULL, 0, 0, 0, '', 0, 0.00, 0, NULL, 0, 0.00, 0.00, 'MOBILE APP'),
(29, 2307, 'A', 0, NULL, NULL, 10, 0, NULL, 0, 0, 0, '', 0, 0.00, 0, NULL, 0, 0.00, 0.00, 'MOBILE APP');

COMMIT TRANSACTION;
GO
