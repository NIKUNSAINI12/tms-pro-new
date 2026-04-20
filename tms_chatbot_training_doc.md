# TMS Application Architecture & Database Schema Documentation
*Training Knowledge Base for Chatbot*

## 1. System Architecture Overview

The Transport Management System (TMS) is a multi-tier enterprise application designed for logistics operations.

### 1.1 Technology Stack
- **Frontend (Mobile)**: React Native (TypeScript).
- **Backend (API)**: ASP.NET Core Web API (C#).
- **Data Access**: Dapper (Lightweight ORM).
- **Database**: SQL Server.

### 1.2 Core Components
- **Docket**: The primary unit of shipment. Every item moved in the system has a unique `DocketNo`.
- **DRS (Delivery Run Sheet)**: A physical or digital manifest assigned to a driver/vehicle for last-mile delivery.
- **Master Data**: Centralized entities like Customers, Drivers, Vehicles, and Locations that provide context to operational data.

---

## 2. Core Operational Schema

### 2.1 Shipment Tracking (Dockets)

#### Table: `CL_Docket`
The primary table for docket headers.
| Column | Type | Description |
| :--- | :--- | :--- |
| `DocketId` | bigint | Primary Key. |
| `DocketNo` | varchar(25) | Unique identifier for the shipment. |
| `DocketDate` | date | The date the shipment was booked. |
| `FromLocationId` | smallint | FK to `CL_Master_Location`. |
| `ToLocationId` | smallint | FK to `CL_Master_Location`. |
| `FromCityId` | smallint | Origin city (FK to `CL_Master_City`). |
| `ToCityId` | smallint | Destination city (FK to `CL_Master_City`). |
| `Packages` | int | Total number of boxes/packets. |
| `ActualWeight` | numeric | Weight as measured. |
| `ChargedWeight` | numeric | Weight used for billing. |
| `IsCancel` | bit | Status flag (1 = Cancelled). |

#### Table: `CL_Docket_Summary`
Stores the current real-time status and metadata for dockets.
table script=:
USE [MKFoods]
GO

/****** Object:  Table [dbo].[CL_Docket_Summary]    Script Date: 08-04-2026 19:42:20 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[CL_Docket_Summary](
	[DocketId] [bigint] NOT NULL,
	[DocketSuffix] [varchar](1) NOT NULL,
	[ToLocationId] [smallint] NOT NULL,
	[Packages] [int] NOT NULL,
	[ActualWeight] [numeric](12, 3) NOT NULL,
	[ChargedWeight] [numeric](12, 3) NULL,
	[LoadingSheetStatus] [bit] NOT NULL,
	[ManifestStatus] [bit] NOT NULL,
	[PrsStatus] [bit] NOT NULL,
	[DeliveryDate] [datetime] NULL,
	[IsDelivered] [bit] NOT NULL,
	[ArrivalPackages] [int] NOT NULL,
	[DeliveredPackages] [int] NOT NULL,
	[UnderDrs] [bit] NOT NULL,
	[CurrentLocationId] [smallint] NOT NULL,
	[ArrivalDate] [date] NULL,
	[DocketStatus] [varchar](250) NOT NULL,
	[StockType] [varchar](50) NOT NULL,
	[ArrivalWeight] [numeric](12, 3) NOT NULL,
	[DeliveryPersonName] [nvarchar](50) NULL,
	[LateDeliveryReasonId] [tinyint] NULL,
	[StockUpdateDate] [datetime] NULL,
	[StockTypeId] [tinyint] NOT NULL,
	[IsSepd] [bit] NOT NULL,
	[Remarks] [nvarchar](200) NOT NULL,
	[FlowTypeId] [tinyint] NOT NULL,
	[DeliveryProcessId] [tinyint] NOT NULL,
	[TripsheetStatus] [bit] NOT NULL,
	[ThcStatus] [bit] NOT NULL,
	[StatusId] [tinyint] NOT NULL,
	[IsTransit] [bit] NOT NULL,
	[IsHold] [bit] NULL,
	[IsDaccUpdated] [bit] NOT NULL,
	[IsAvailableForDRS] [bit] NULL,
	[IsTransfered] [bit] NULL,
	[DeliveryStatus] [tinyint] NULL,
	[ReceiverType] [tinyint] NULL,
	[PartDeliveryReasonId] [int] NULL,
	[UndeliveredReasonId] [int] NULL,
	[IsRTO] [bit] NOT NULL,
 CONSTRAINT [PK_CL_Docket_Summary] PRIMARY KEY CLUSTERED 
(
	[DocketId] ASC,
	[DocketSuffix] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[CL_Docket_Summary] ADD  CONSTRAINT [DK_CL_Docket_Summary_LoadingSheetStatus]  DEFAULT ((0)) FOR [LoadingSheetStatus]
GO

ALTER TABLE [dbo].[CL_Docket_Summary] ADD  CONSTRAINT [DK_CL_Docket_Summary_IsManifestGenerate]  DEFAULT ((0)) FOR [ManifestStatus]
GO

ALTER TABLE [dbo].[CL_Docket_Summary] ADD  CONSTRAINT [DK_CL_Docket_Summary_IsPrsGenerate]  DEFAULT ((0)) FOR [PrsStatus]
GO

ALTER TABLE [dbo].[CL_Docket_Summary] ADD  CONSTRAINT [DK_CL_Docket_Summary_IsDelivered]  DEFAULT ((0)) FOR [IsDelivered]
GO

ALTER TABLE [dbo].[CL_Docket_Summary] ADD  CONSTRAINT [DK_CL_Docket_Summary_ArrivalPackages]  DEFAULT ((0)) FOR [ArrivalPackages]
GO

ALTER TABLE [dbo].[CL_Docket_Summary] ADD  CONSTRAINT [DK_CL_Docket_Summary_DeliveredPackages]  DEFAULT ((0)) FOR [DeliveredPackages]
GO

ALTER TABLE [dbo].[CL_Docket_Summary] ADD  CONSTRAINT [DK_CL_Docket_Summary_EntryDate]  DEFAULT ((0)) FOR [UnderDrs]
GO

ALTER TABLE [dbo].[CL_Docket_Summary] ADD  CONSTRAINT [DK_CL_Docket_Summary_ArrivalWeight]  DEFAULT ((0)) FOR [ArrivalWeight]
GO

ALTER TABLE [dbo].[CL_Docket_Summary] ADD  CONSTRAINT [DK_CL_Docket_Summary_StockTypeId]  DEFAULT ((1)) FOR [StockTypeId]
GO

ALTER TABLE [dbo].[CL_Docket_Summary] ADD  CONSTRAINT [DK_CL_Docket_Summary_IsSepd]  DEFAULT ((0)) FOR [IsSepd]
GO

ALTER TABLE [dbo].[CL_Docket_Summary] ADD  CONSTRAINT [DK_CL_Docket_Summary_Remarks]  DEFAULT ('') FOR [Remarks]
GO

ALTER TABLE [dbo].[CL_Docket_Summary] ADD  CONSTRAINT [DK_CL_Docket_Summary_FlowTypeId]  DEFAULT ((1)) FOR [FlowTypeId]
GO

ALTER TABLE [dbo].[CL_Docket_Summary] ADD  CONSTRAINT [DK_CL_Docket_Summary_DeliveryProcessId]  DEFAULT ((0)) FOR [DeliveryProcessId]
GO

ALTER TABLE [dbo].[CL_Docket_Summary] ADD  CONSTRAINT [DK_CL_Docket_Summary_TripsheetStatus]  DEFAULT ((0)) FOR [TripsheetStatus]
GO

ALTER TABLE [dbo].[CL_Docket_Summary] ADD  CONSTRAINT [DK_CL_Docket_Summary_ThcStatus]  DEFAULT ((0)) FOR [ThcStatus]
GO

ALTER TABLE [dbo].[CL_Docket_Summary] ADD  CONSTRAINT [DK_CL_Docket_Summary_IsTransit]  DEFAULT ((0)) FOR [IsTransit]
GO

ALTER TABLE [dbo].[CL_Docket_Summary] ADD  CONSTRAINT [DK_CL_Docket_Summary_IsHold]  DEFAULT ((0)) FOR [IsHold]
GO

ALTER TABLE [dbo].[CL_Docket_Summary] ADD  DEFAULT ((0)) FOR [IsDaccUpdated]
GO

ALTER TABLE [dbo].[CL_Docket_Summary] ADD  DEFAULT ((0)) FOR [IsTransfered]
GO

ALTER TABLE [dbo].[CL_Docket_Summary] ADD  DEFAULT ((0)) FOR [IsRTO]
GO

ALTER TABLE [dbo].[CL_Docket_Summary]  WITH NOCHECK ADD  CONSTRAINT [FK_CL_Docket_Summary_DocketId_CL_Docket] FOREIGN KEY([DocketId])
REFERENCES [dbo].[CL_Docket] ([DocketId])
GO

ALTER TABLE [dbo].[CL_Docket_Summary] NOCHECK CONSTRAINT [FK_CL_Docket_Summary_DocketId_CL_Docket]
GO

ALTER TABLE [dbo].[CL_Docket_Summary]  WITH NOCHECK ADD  CONSTRAINT [FK_CL_Docket_Summary_ToLocationId_CL_Master_Location] FOREIGN KEY([ToLocationId])
REFERENCES [dbo].[CL_Master_Location] ([LocationId])
GO

ALTER TABLE [dbo].[CL_Docket_Summary] NOCHECK CONSTRAINT [FK_CL_Docket_Summary_ToLocationId_CL_Master_Location]
GO

ALTER TABLE [dbo].[CL_Docket_Summary]  WITH NOCHECK ADD  CONSTRAINT [CK_CL_Docket_Summary_Packages] CHECK  (([Packages]>(0)))
GO

ALTER TABLE [dbo].[CL_Docket_Summary] NOCHECK CONSTRAINT [CK_CL_Docket_Summary_Packages]
GO




#### Table: `CL_Docket_Status` (History)
Stores the audit trail of status changes for each docket.
script=:
USE [MKFoods]
GO

/****** Object:  Table [dbo].[CL_Docket_Status]    Script Date: 08-04-2026 19:51:43 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[CL_Docket_Status](
	[StatusTrnId] [bigint] IDENTITY(1,1) NOT NULL,
	[DocketId] [bigint] NOT NULL,
	[DocketSuffix] [varchar](1) NOT NULL,
	[StatueDate] [datetime] NOT NULL,
	[Status] [varchar](250) NOT NULL,
	[EntryDate] [datetime] NOT NULL,
	[LocationId] [smallint] NOT NULL,
	[StatusId] [tinyint] NOT NULL,
	[Remark] [varchar](max) NULL,
	[Latitude] [varchar](50) NULL,
	[Longitude] [varchar](50) NULL,
	[IsActive] [bit] NULL,
	[DeactivatedBy] [int] NULL,
	[DeactivatedOn] [datetime] NULL,
 CONSTRAINT [PK_CL_Docket_Status] PRIMARY KEY CLUSTERED 
(
	[StatusTrnId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

ALTER TABLE [dbo].[CL_Docket_Status] ADD  CONSTRAINT [DF__CL_Docket__IsAct__0882A544]  DEFAULT ((1)) FOR [IsActive]
GO

ALTER TABLE [dbo].[CL_Docket_Status]  WITH CHECK ADD  CONSTRAINT [FK_CL_Docket_Status_DocketId_Docket_Summary] FOREIGN KEY([DocketId], [DocketSuffix])
REFERENCES [dbo].[CL_Docket_Summary] ([DocketId], [DocketSuffix])
GO

ALTER TABLE [dbo].[CL_Docket_Status] CHECK CONSTRAINT [FK_CL_Docket_Status_DocketId_Docket_Summary]
GO

ALTER TABLE [dbo].[CL_Docket_Status]  WITH CHECK ADD  CONSTRAINT [FK_CL_Docket_Status_LocationId_CL_Master_Location] FOREIGN KEY([LocationId])
REFERENCES [dbo].[CL_Master_Location] ([LocationId])
GO

ALTER TABLE [dbo].[CL_Docket_Status] CHECK CONSTRAINT [FK_CL_Docket_Status_LocationId_CL_Master_Location]
GO




---

### 2.2 Delivery Operations (DRS)

#### Table: `CL_Drs_Header`
The delievery run sheet(drs) assigned to a specific delivery vehicle . Every drs contains many dockets
Script=:
USE [MKFoods]
GO

/****** Object:  Table [dbo].[CL_Drs_Header]    Script Date: 08-04-2026 19:44:48 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[CL_Drs_Header](
	[DrsId] [bigint] NOT NULL,
	[DrsNo] [varchar](25) NULL,
	[DrsDate] [datetime] NOT NULL,
	[ManualDrsNo] [nvarchar](50) NULL,
	[LocationId] [smallint] NOT NULL,
	[IsBookedByBa] [bit] NOT NULL,
	[BookedBy] [smallint] NOT NULL,
	[IsAdhoc] [bit] NOT NULL,
	[ContractId] [smallint] NULL,
	[VendorId] [smallint] NOT NULL,
	[VendorName] [nvarchar](50) NOT NULL,
	[SupplierName] [nvarchar](50) NULL,
	[SupplierMobileNo] [varchar](15) NULL,
	[TripsheetId] [int] NULL,
	[VehicleId] [smallint] NOT NULL,
	[VehicleNo] [nvarchar](50) NOT NULL,
	[VehicleTypeId] [smallint] NOT NULL,
	[FtlTypeId] [smallint] NOT NULL,
	[RegistrationDate] [date] NOT NULL,
	[EngineNo] [nvarchar](25) NOT NULL,
	[ChassisNo] [nvarchar](25) NOT NULL,
	[RcBookNo] [nvarchar](25) NOT NULL,
	[InsuranceValidityDate] [date] NOT NULL,
	[FitnessValidityDate] [date] NOT NULL,
	[PermitValidityDate] [date] NOT NULL,
	[FirstDriverName] [nvarchar](50) NOT NULL,
	[FirstDriverMobileNo] [nvarchar](15) NOT NULL,
	[FirstDriverLicenseNo] [nvarchar](25) NOT NULL,
	[FirstDriverLicenseIssueBy] [nvarchar](50) NOT NULL,
	[FirstDriverLicenseValidityDate] [date] NOT NULL,
	[SecondDriverName] [nvarchar](50) NULL,
	[SecondDriverMobileNo] [nvarchar](15) NULL,
	[SecondDriverLicenseNo] [nvarchar](25) NULL,
	[SecondDriverLicenseIssueBy] [nvarchar](50) NULL,
	[SecondDriverLicenseValidityDate] [date] NULL,
	[StartKm] [int] NOT NULL,
	[EndKm] [int] NOT NULL,
	[OutgoingRemark] [nvarchar](200) NOT NULL,
	[IsOverLoaded] [bit] NOT NULL,
	[OverLoadedReasonId] [tinyint] NULL,
	[WeightLoaded] [numeric](12, 2) NOT NULL,
	[CapacityUtilization] [numeric](5, 2) NOT NULL,
	[TotalDocket] [smallint] NOT NULL,
	[TotalPackages] [int] NOT NULL,
	[TotalActualWeight] [numeric](12, 2) NOT NULL,
	[ContractAmount] [numeric](12, 2) NOT NULL,
	[BalanceLocationId] [smallint] NOT NULL,
	[AdvanceAmount] [numeric](12, 2) NOT NULL,
	[AdvanceLocationId] [smallint] NULL,
	[FinacialStatus] [tinyint] NOT NULL,
	[IsCancel] [bit] NOT NULL,
	[CancelDate] [datetime] NULL,
	[CancelReason] [nvarchar](200) NULL,
	[EntryBy] [smallint] NOT NULL,
	[EntryDate] [datetime] NOT NULL,
	[CompanyId] [tinyint] NOT NULL,
	[IsUpdated] [bit] NOT NULL,
	[UpdateBy] [smallint] NULL,
	[UpdateDate] [datetime] NULL,
	[OtherAmount] [numeric](9, 2) NOT NULL,
	[CancelBy] [smallint] NULL,
	[EwayBillNo] [varchar](12) NOT NULL,
	[EwayBillIssueDate] [date] NULL,
	[EwayBillExpiryDate] [date] NULL,
	[TransportModeId] [tinyint] NOT NULL,
	[FromCityId] [smallint] NULL,
	[ToCityId] [smallint] NULL,
	[LocationUpdatedBy] [smallint] NULL,
	[LocationUpdatedDate] [datetime] NULL,
	[IsOutCapacity] [bit] NOT NULL,
	[UndeliveredDate] [datetime] NULL,
	[UndeliveredReason] [nvarchar](200) NULL,
	[IsMultiAdvApply] [bit] NULL,
	[isLabourBilling] [bit] NULL,
	[TotalLabourAmount] [numeric](18, 2) NULL,
	[PanNo] [varchar](15) NULL,
	[DrsCloseRemarks] [nvarchar](500) NULL,
	[IsAdvancePaymentDone] [bit] NULL,
	[FEUserId] [varchar](15) NULL,
 CONSTRAINT [PK_CL_Drs_Header] PRIMARY KEY CLUSTERED 
(
	[DrsId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UK_CL_Drs_Header_DrsNo] UNIQUE NONCLUSTERED 
(
	[DrsNo] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[CL_Drs_Header] ADD  CONSTRAINT [DK_CL_Drs_Header_ManualDrsNo]  DEFAULT ('') FOR [ManualDrsNo]
GO

ALTER TABLE [dbo].[CL_Drs_Header] ADD  CONSTRAINT [DK_CL_Drs_Header_IsBookedByBa]  DEFAULT ((0)) FOR [IsBookedByBa]
GO

ALTER TABLE [dbo].[CL_Drs_Header] ADD  CONSTRAINT [DK_CL_Drs_Header_IsAdhoc]  DEFAULT ((0)) FOR [IsAdhoc]
GO

ALTER TABLE [dbo].[CL_Drs_Header] ADD  CONSTRAINT [DK_CL_Drs_Header_ContractId]  DEFAULT ((0)) FOR [ContractId]
GO

ALTER TABLE [dbo].[CL_Drs_Header] ADD  CONSTRAINT [DK_CL_Drs_Header_SupplierName]  DEFAULT ('') FOR [SupplierName]
GO

ALTER TABLE [dbo].[CL_Drs_Header] ADD  CONSTRAINT [DK_CL_Drs_Header_SupplierMobileNo]  DEFAULT ('') FOR [SupplierMobileNo]
GO

ALTER TABLE [dbo].[CL_Drs_Header] ADD  CONSTRAINT [DK_CL_Drs_Header_TripsheetId]  DEFAULT ((0)) FOR [TripsheetId]
GO

ALTER TABLE [dbo].[CL_Drs_Header] ADD  CONSTRAINT [DK_CL_Drs_Header_SecondDriverName]  DEFAULT ('') FOR [SecondDriverName]
GO

ALTER TABLE [dbo].[CL_Drs_Header] ADD  CONSTRAINT [DK_CL_Drs_Header_SecondDriverMobileNo]  DEFAULT ('') FOR [SecondDriverMobileNo]
GO

ALTER TABLE [dbo].[CL_Drs_Header] ADD  CONSTRAINT [DK_CL_Drs_Header_SecondDriverLicenseNo]  DEFAULT ('') FOR [SecondDriverLicenseNo]
GO

ALTER TABLE [dbo].[CL_Drs_Header] ADD  CONSTRAINT [DK_CL_Drs_Header_SecondDriverLicenseIssueBy]  DEFAULT ('') FOR [SecondDriverLicenseIssueBy]
GO

ALTER TABLE [dbo].[CL_Drs_Header] ADD  CONSTRAINT [DK_CL_Drs_Header_StartKm]  DEFAULT ((0)) FOR [StartKm]
GO

ALTER TABLE [dbo].[CL_Drs_Header] ADD  CONSTRAINT [DK_CL_Drs_Header_EndKm]  DEFAULT ((0)) FOR [EndKm]
GO

ALTER TABLE [dbo].[CL_Drs_Header] ADD  CONSTRAINT [DK_CL_Drs_Header_IsOverLoaded]  DEFAULT ((0)) FOR [IsOverLoaded]
GO

ALTER TABLE [dbo].[CL_Drs_Header] ADD  CONSTRAINT [DK_CL_Drs_Header_OverLoadedReasonId]  DEFAULT ((0)) FOR [OverLoadedReasonId]
GO

ALTER TABLE [dbo].[CL_Drs_Header] ADD  CONSTRAINT [DK_CL_Drs_Header_IsCancel]  DEFAULT ((0)) FOR [IsCancel]
GO

ALTER TABLE [dbo].[CL_Drs_Header] ADD  CONSTRAINT [DK_CL_Drs_Header_CancelReason]  DEFAULT ('') FOR [CancelReason]
GO

ALTER TABLE [dbo].[CL_Drs_Header] ADD  CONSTRAINT [DK_CL_Drs_Header_EntryDate]  DEFAULT (getdate()) FOR [EntryDate]
GO

ALTER TABLE [dbo].[CL_Drs_Header] ADD  CONSTRAINT [DK_CL_Drs_Header_IsOutCapacity]  DEFAULT ((0)) FOR [IsOutCapacity]
GO

ALTER TABLE [dbo].[CL_Drs_Header] ADD  DEFAULT ((0)) FOR [IsMultiAdvApply]
GO

ALTER TABLE [dbo].[CL_Drs_Header]  WITH NOCHECK ADD  CONSTRAINT [FK_CL_Drs_Header_EntryBy_CL_Master_User] FOREIGN KEY([EntryBy])
REFERENCES [dbo].[CL_Master_User] ([UserId])
GO

ALTER TABLE [dbo].[CL_Drs_Header] NOCHECK CONSTRAINT [FK_CL_Drs_Header_EntryBy_CL_Master_User]
GO

ALTER TABLE [dbo].[CL_Drs_Header]  WITH NOCHECK ADD  CONSTRAINT [FK_CL_Drs_Header_LocationId_CL_Master_Location] FOREIGN KEY([LocationId])
REFERENCES [dbo].[CL_Master_Location] ([LocationId])
GO

ALTER TABLE [dbo].[CL_Drs_Header] NOCHECK CONSTRAINT [FK_CL_Drs_Header_LocationId_CL_Master_Location]
GO

ALTER TABLE [dbo].[CL_Drs_Header]  WITH NOCHECK ADD  CONSTRAINT [FK_CL_Drs_Header_VehicleId_CL_Master_Vehicle] FOREIGN KEY([VehicleId])
REFERENCES [dbo].[CL_Master_Vehicle] ([VehicleId])
GO

ALTER TABLE [dbo].[CL_Drs_Header] NOCHECK CONSTRAINT [FK_CL_Drs_Header_VehicleId_CL_Master_Vehicle]
GO




#### Table: `CL_Drs_Detail`
Mapping between Dockets and DRS . contains the list of all dockets inside a drs.
script=:
USE [MKFoods]
GO

/****** Object:  Table [dbo].[CL_Drs_Detail]    Script Date: 08-04-2026 19:53:27 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[CL_Drs_Detail](
	[DrsId] [bigint] NOT NULL,
	[DocketId] [bigint] NOT NULL,
	[DocketSuffix] [varchar](1) NOT NULL,
	[IsDelivered] [bit] NOT NULL,
	[DeliveryDate] [date] NULL,
	[DeliveryTime] [time](7) NULL,
	[DeliveryDateTime]  AS ((CONVERT([datetime],[DeliveryDate],(0))+' ')+[DeliveryTime]),
	[ArrivedPackages] [int] NOT NULL,
	[DeliveredPackages] [int] NOT NULL,
	[DeliveryPersonName] [nvarchar](50) NULL,
	[PartDeliveryReasonId] [tinyint] NULL,
	[LateDeliveryReasonId] [tinyint] NULL,
	[UndeliveredReasonId] [tinyint] NULL,
	[Remark] [nvarchar](200) NULL,
	[isLabourBill] [bit] NULL,
	[LabourAmount] [numeric](18, 2) NULL,
	[IsRTO] [bit] NULL,
	[ScanPkt] [numeric](18, 2) NULL,
	[IsClosed] [bit] NULL,
	[PendingAmount] [decimal](18, 2) NULL,
	[AmountCollected] [decimal](18, 2) NULL,
 CONSTRAINT [PK_CL_Drs_Detail] PRIMARY KEY CLUSTERED 
(
	[DrsId] ASC,
	[DocketId] ASC,
	[DocketSuffix] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[CL_Drs_Detail] ADD  CONSTRAINT [DK_CL_Drs_Detail_IsDelivered]  DEFAULT ((0)) FOR [IsDelivered]
GO

ALTER TABLE [dbo].[CL_Drs_Detail] ADD  CONSTRAINT [DK_CL_Drs_Detail_DeliveredPackages]  DEFAULT ((0)) FOR [DeliveredPackages]
GO

ALTER TABLE [dbo].[CL_Drs_Detail] ADD  CONSTRAINT [DK_CL_Drs_Detail_DeliveryPersonName]  DEFAULT ('') FOR [DeliveryPersonName]
GO

ALTER TABLE [dbo].[CL_Drs_Detail] ADD  CONSTRAINT [DK_CL_Drs_Detail_PartDeliveryReasonId]  DEFAULT ((0)) FOR [PartDeliveryReasonId]
GO

ALTER TABLE [dbo].[CL_Drs_Detail] ADD  CONSTRAINT [DK_CL_Drs_Detail_LateDeliveryReasonId]  DEFAULT ((0)) FOR [LateDeliveryReasonId]
GO

ALTER TABLE [dbo].[CL_Drs_Detail] ADD  CONSTRAINT [DK_CL_Drs_Detail_UndeliveredReasonId]  DEFAULT ((0)) FOR [UndeliveredReasonId]
GO

ALTER TABLE [dbo].[CL_Drs_Detail] ADD  CONSTRAINT [DK_CL_Drs_Detail_Remark]  DEFAULT ('') FOR [Remark]
GO

ALTER TABLE [dbo].[CL_Drs_Detail]  WITH CHECK ADD  CONSTRAINT [FK_CL_Drs_Detail_DocketId_CL_Docket_Summary] FOREIGN KEY([DocketId], [DocketSuffix])
REFERENCES [dbo].[CL_Docket_Summary] ([DocketId], [DocketSuffix])
GO

ALTER TABLE [dbo].[CL_Drs_Detail] CHECK CONSTRAINT [FK_CL_Drs_Detail_DocketId_CL_Docket_Summary]
GO

ALTER TABLE [dbo].[CL_Drs_Detail]  WITH CHECK ADD  CONSTRAINT [FK_CL_Drs_Detail_DrsId_CL_Drs_Header] FOREIGN KEY([DrsId])
REFERENCES [dbo].[CL_Drs_Header] ([DrsId])
GO

ALTER TABLE [dbo].[CL_Drs_Detail] CHECK CONSTRAINT [FK_CL_Drs_Detail_DrsId_CL_Drs_Header]
GO




---

### 2.3 Part-Wise Tracking (Inventory/Invoice Line Items)

#### Table: `CL_Docket_Invoice_Part`
Details of specific items (SKUs/Parts) within a docket.
script=:
USE [MKFoods]
GO

/****** Object:  Table [dbo].[CL_Docket_Invoice_Part]    Script Date: 08-04-2026 19:57:16 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[CL_Docket_Invoice_Part](
	[DocketId] [bigint] NOT NULL,
	[InvoiceId] [bigint] NOT NULL,
	[PartId] [int] NOT NULL,
	[PartName] [nvarchar](100) NOT NULL,
	[Quantity] [numeric](12, 3) NOT NULL,
	[PartAmount] [numeric](12, 3) NULL,
	[IsCod] [bit] NULL,
	[PackingTypeId] [smallint] NULL,
	[ReferenceNo] [varchar](200) NULL,
	[Length] [numeric](9, 2) NULL,
	[Breadth] [numeric](9, 2) NULL,
	[Height] [numeric](9, 2) NULL,
	[VolumetricWeight] [numeric](18, 3) NULL,
	[weight] [numeric](12, 3) NULL
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[CL_Docket_Invoice_Part] ADD  DEFAULT ((0)) FOR [IsCod]
GO




#### Table: `CL_Drs_Detail_Part` (Transaction History)
Tracks quantities delivered for individual parts during a DRS closing.
- **Used for**: Partial deliveries and COD (Cash on Delivery) collection tracking.
USE [MKFoods]
GO

/****** Object:  Table [dbo].[CL_Docket_Invoice_Part]    Script Date: 08-04-2026 20:01:37 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[CL_Docket_Invoice_Part](
	[DocketId] [bigint] NOT NULL,
	[InvoiceId] [bigint] NOT NULL,
	[PartId] [int] NOT NULL,
	[PartName] [nvarchar](100) NOT NULL,
	[Quantity] [numeric](12, 3) NOT NULL,
	[PartAmount] [numeric](12, 3) NULL,
	[IsCod] [bit] NULL,
	[PackingTypeId] [smallint] NULL,
	[ReferenceNo] [varchar](200) NULL,
	[Length] [numeric](9, 2) NULL,
	[Breadth] [numeric](9, 2) NULL,
	[Height] [numeric](9, 2) NULL,
	[VolumetricWeight] [numeric](18, 3) NULL,
	[weight] [numeric](12, 3) NULL
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[CL_Docket_Invoice_Part] ADD  DEFAULT ((0)) FOR [IsCod]
GO



---

## 3. Master Data Schema

### 3.1 Locations & Geography
- **`CL_Master_Location`**: Branches/Hubs (e.g., `LocationCode`, `LocationName`).
- **`CL_Master_City`**: Geographical cities.
- **`CL_Master_Pincode`**: Pincode-to-City mapping.

### 3.2 Key Entities
- **`CL_Master_Customer`**: Consignors (Senders) and Consignees (Receivers).
- **`CL_Master_Driver`**: Driver information (Name, License, Phone).
- **`CL_Master_Vehicle`**: Truck details (Vehicle No, Capacity).
- **`CL_Master_User`**: System users (Drivers, Managers, Operators).

---

## 4. Key Business Logic Mappings

### 4.1 Status Definitions (`CL_Master_General`)
Statuses are driven by `CodeTypeId = 77`.
- **Primary Statuses**: Booked (1), In-Transit (2), Delivered (3), Undelivered (4), Partially Delivered (5).
script=:
USE [MKFoods]
GO

/****** Object:  Table [dbo].[CL_Master_General]    Script Date: 08-04-2026 21:55:51 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[CL_Master_General](
	[CodeTypeId] [smallint] NOT NULL,
	[CodeId] [smallint] NOT NULL,
	[CodeDescription] [nvarchar](100) NULL,
	[IsActive] [bit] NOT NULL,
	[EntryBy] [smallint] NOT NULL,
	[EntryDate] [datetime] NOT NULL,
	[UpdateBy] [smallint] NULL,
	[UpdateDate] [datetime] NULL,
 CONSTRAINT [PK_CL_Master_General] PRIMARY KEY CLUSTERED 
(
	[CodeTypeId] ASC,
	[CodeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UK_CL_Master_General_CodeTypeCodeDescription] UNIQUE NONCLUSTERED 
(
	[CodeTypeId] ASC,
	[CodeDescription] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[CL_Master_General] ADD  CONSTRAINT [DK_CL_Master_General_IsActive]  DEFAULT ((1)) FOR [IsActive]
GO

ALTER TABLE [dbo].[CL_Master_General] ADD  CONSTRAINT [DK_CL_Master_General_EntryDate]  DEFAULT (getdate()) FOR [EntryDate]
GO

ALTER TABLE [dbo].[CL_Master_General]  WITH NOCHECK ADD  CONSTRAINT [FK_CL_Master_General_CodeTypeId_CL_Master_CodeType] FOREIGN KEY([CodeTypeId])
REFERENCES [dbo].[CL_Master_CodeType] ([CodeTypeId])
GO

ALTER TABLE [dbo].[CL_Master_General] NOCHECK CONSTRAINT [FK_CL_Master_General_CodeTypeId_CL_Master_CodeType]
GO




### 4.2 Application Menu Permissions (`DashboardMenuAccess`)
Controls visibility of features in the mobile app.
- **Key Columns**: `MenuKey`, `IsVisible`, `AllowedDistance` (Geofencing limit).


cl_master_city
script=:
USE [MKFoods]
GO

/****** Object:  Table [dbo].[CL_Master_City]    Script Date: 08-04-2026 22:05:55 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[CL_Master_City](
	[StateId] [smallint] NOT NULL,
	[ZoneId] [tinyint] NOT NULL,
	[CityId] [smallint] NOT NULL,
	[CityName] [nvarchar](50) NULL,
	[IsPermitRequired] [bit] NOT NULL,
	[IsActive] [bit] NOT NULL,
	[EntryBy] [smallint] NOT NULL,
	[EntryDate] [datetime] NOT NULL,
	[UpdateBy] [smallint] NULL,
	[UpdateDate] [datetime] NULL,
	[IsOdaApplicable] [bit] NOT NULL,
	[OdaKm] [numeric](3, 0) NOT NULL,
 CONSTRAINT [PK_CL_Master_City] PRIMARY KEY CLUSTERED 
(
	[CityId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[CL_Master_City] ADD  CONSTRAINT [DK_CL_Master_City_IsActive]  DEFAULT ((1)) FOR [IsActive]
GO

ALTER TABLE [dbo].[CL_Master_City] ADD  CONSTRAINT [DK_CL_Master_City_EntryDate]  DEFAULT (getdate()) FOR [EntryDate]
GO

ALTER TABLE [dbo].[CL_Master_City] ADD  CONSTRAINT [DK_CL_Master_City_IsOdaApplicable]  DEFAULT ((0)) FOR [IsOdaApplicable]
GO

ALTER TABLE [dbo].[CL_Master_City] ADD  CONSTRAINT [Df_CL_Master_City_OdaKm]  DEFAULT ((0)) FOR [OdaKm]
GO

ALTER TABLE [dbo].[CL_Master_City]  WITH NOCHECK ADD  CONSTRAINT [FK_CL_Master_City_CL_Master_Zone] FOREIGN KEY([ZoneId])
REFERENCES [dbo].[CL_Master_Zone] ([ZoneId])
GO

ALTER TABLE [dbo].[CL_Master_City] NOCHECK CONSTRAINT [FK_CL_Master_City_CL_Master_Zone]
GO

ALTER TABLE [dbo].[CL_Master_City]  WITH NOCHECK ADD  CONSTRAINT [FK_CL_Master_City_StateId_CL_Master_State] FOREIGN KEY([StateId])
REFERENCES [dbo].[CL_Master_State] ([StateId])
GO

ALTER TABLE [dbo].[CL_Master_City] NOCHECK CONSTRAINT [FK_CL_Master_City_StateId_CL_Master_State]
GO

table=: cl_master_location
script=:
USE [MKFoods]
GO

/****** Object:  Table [dbo].[CL_Master_Location]    Script Date: 08-04-2026 22:07:39 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[CL_Master_Location](
	[LocationId] [smallint] NOT NULL,
	[CountryId] [tinyint] NULL,
	[LocationHierarchyId] [tinyint] NOT NULL,
	[LocationCode] [nvarchar](10) NOT NULL,
	[LocationName] [nvarchar](50) NOT NULL,
	[ReportLocationId] [smallint] NULL,
	[Address] [nvarchar](300) NOT NULL,
	[MobileNo] [varchar](15) NOT NULL,
	[EmailId] [varchar](50) NOT NULL,
	[StartDate] [date] NOT NULL,
	[EndDate] [date] NULL,
	[IsComputerized] [bit] NOT NULL,
	[OwnershipTypeId] [tinyint] NOT NULL,
	[CityId] [smallint] NULL,
	[Pincode] [varchar](10) NOT NULL,
	[ReportLocationCode] [nvarchar](10) NULL,
	[ReportLocationName] [nvarchar](50) NULL,
	[IsCutOffApplicable] [bit] NOT NULL,
	[CutOffStartTime] [time](7) NULL,
	[CutOffEndTime] [time](7) NULL,
	[IsActive] [bit] NOT NULL,
	[EntryBy] [smallint] NOT NULL,
	[EntryDate] [datetime] NOT NULL,
	[UpdateBy] [smallint] NULL,
	[UpdateDate] [datetime] NULL,
	[ownershipLocationId] [smallint] NULL,
	[InternalLocationCode] [nvarchar](10) NULL,
 CONSTRAINT [PK_CL_Master_Location] PRIMARY KEY CLUSTERED 
(
	[LocationId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [IX_CL_Master_Location] UNIQUE NONCLUSTERED 
(
	[LocationCode] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[CL_Master_Location] ADD  CONSTRAINT [DK_CL_Master_Location_IsCutOfApplicable]  DEFAULT ((0)) FOR [IsCutOffApplicable]
GO

ALTER TABLE [dbo].[CL_Master_Location] ADD  CONSTRAINT [DK_CL_Master_Location_IsActive]  DEFAULT ((1)) FOR [IsActive]
GO

ALTER TABLE [dbo].[CL_Master_Location] ADD  CONSTRAINT [DK_CL_Master_Location_EntryDate]  DEFAULT (getdate()) FOR [EntryDate]
GO

ALTER TABLE [dbo].[CL_Master_Location]  WITH NOCHECK ADD  CONSTRAINT [FK_CL_Master_Location_CityId_CL_Master_City] FOREIGN KEY([CityId])
REFERENCES [dbo].[CL_Master_City] ([CityId])
GO

ALTER TABLE [dbo].[CL_Master_Location] NOCHECK CONSTRAINT [FK_CL_Master_Location_CityId_CL_Master_City]
GO

ALTER TABLE [dbo].[CL_Master_Location]  WITH NOCHECK ADD  CONSTRAINT [FK_CL_Master_Location_ReportLocationId_CL_Master_Location] FOREIGN KEY([ReportLocationId])
REFERENCES [dbo].[CL_Master_Location] ([LocationId])
GO

ALTER TABLE [dbo].[CL_Master_Location] NOCHECK CONSTRAINT [FK_CL_Master_Location_ReportLocationId_CL_Master_Location]
GO


table=: cl_master_pincode
USE [MKFoods]
GO

/****** Object:  Table [dbo].[CL_Master_Pincode]    Script Date: 08-04-2026 22:11:27 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[CL_Master_Pincode](
	[PincodeId] [int] NOT NULL,
	[CityId] [smallint] NOT NULL,
	[Pincode] [varchar](10) NOT NULL,
	[Area] [nvarchar](50) NOT NULL,
	[LocationId] [smallint] NULL,
	[IsActive] [bit] NOT NULL,
	[EntryBy] [smallint] NOT NULL,
	[EntryDate] [datetime] NOT NULL,
	[UpdateBy] [smallint] NULL,
	[UpdateDate] [datetime] NULL,
	[FromLocationId] [smallint] NULL,
	[Latitude] [varchar](50) NULL,
	[Longitude] [varchar](50) NULL,
	[ODAKm] [smallint] NULL,
	[IsODAApp] [bit] NULL,
 CONSTRAINT [PK_CL_Master_Pincode] PRIMARY KEY CLUSTERED 
(
	[PincodeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[CL_Master_Pincode] ADD  CONSTRAINT [DK_CL_Master_Pincode_IsActive]  DEFAULT ((1)) FOR [IsActive]
GO

ALTER TABLE [dbo].[CL_Master_Pincode] ADD  CONSTRAINT [DK_CL_Master_Pincode_EntryDate]  DEFAULT (getdate()) FOR [EntryDate]
GO

ALTER TABLE [dbo].[CL_Master_Pincode]  WITH NOCHECK ADD  CONSTRAINT [FK_CL_Master_Pincode_CityId_CL_Master_City] FOREIGN KEY([CityId])
REFERENCES [dbo].[CL_Master_City] ([CityId])
GO

ALTER TABLE [dbo].[CL_Master_Pincode] NOCHECK CONSTRAINT [FK_CL_Master_Pincode_CityId_CL_Master_City]
GO

ALTER TABLE [dbo].[CL_Master_Pincode]  WITH NOCHECK ADD  CONSTRAINT [FK_CL_Master_Pincode_LocationId_CL_Master_Location] FOREIGN KEY([LocationId])
REFERENCES [dbo].[CL_Master_Location] ([LocationId])
GO

ALTER TABLE [dbo].[CL_Master_Pincode] NOCHECK CONSTRAINT [FK_CL_Master_Pincode_LocationId_CL_Master_Location]
GO







### 4.3 Data Flow: DRS Closing
1. Driver selects a Docket in the Mobile App.
2. If the Docket has parts, UI displays list from `CL_Docket_Invoice_Part`.
3. Driver enters `DeliveredQty` and `CollectedAmount`.
4. API calls `CloseDrsAsync`, which updates `CL_Drs_Detail` and logs history in `CL_Drs_Detail_Part`.
5. Docket status in `CL_Docket_Summary` is updated to Delivered or Partial.

---

## 5. Relationship Diagram (Foreign Keys)
- `CL_Docket` -> `CL_Master_Location` (on `From/To LocationId`)

- `CL_Drs_Header` -> `CL_Master_Vehicle` (on `VehicleId`)
table->cl_master_vehicle(contains info of all vehicle anywhere we see about vehicle we can connect it with VehicleId column )

- `CL_Drs_Detail` -> `CL_Drs_Header` (on `DrsId`)
- `CL_Drs_Detail` -> `CL_Docket` (on `DocketId`)
- `CL_Drs_Detail_Part` -> `CL_Drs_Detail` (on `DrsDocketId`)
- `CL_Master_User` -> `CL_Master_Location` (on `LocationId`)

now see where ever city id is to get actual city we have to see CL_Master_City for actual city same with location id to cl_master_location, same with pin code, table cl_master_pincode

---
*Note: This database contains 402 tables in total. Only the primary operational and master tables relevant to the core logic are detailed above to optimize chatbot training context.*
