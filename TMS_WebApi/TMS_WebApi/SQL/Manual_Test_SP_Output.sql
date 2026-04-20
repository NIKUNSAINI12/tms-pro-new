USE [MKFoods]
GO

DECLARE @XmlData XML = '
<DrsClose>
  <DrsId>8801</DrsId>
  <EndKm>1500</EndKm>
  <UpdateBy>1</UpdateBy>
  <DocketDetails>
    <DrsDocket>
      <DocketId>88001</DocketId>
      <DocketSuffix>.</DocketSuffix>
      <IsDelivered>0</IsDelivered>
      <DeliveredPackages>1</DeliveredPackages>
      <PersonName>Manual DB Test Recipient</PersonName>
      <PartDeliveryReasonId>REASON_5</PartDeliveryReasonId>
      <AmountCollected>500</AmountCollected>
      <Latitude>28.6139</Latitude>
      <Longitude>77.2090</Longitude>
      <DeliverPart>
        <InvoiceId>10</InvoiceId>
        <PartId>1</PartId>
        <PartName>LED Monitor 32"</PartName>
        <TotalQty>3</TotalQty>
        <DeliveredQty>1</DeliveredQty>
        <CollectedAmount>500</CollectedAmount>
      </DeliverPart>
    </DrsDocket>
  </DocketDetails>
</DrsClose>';

-- Execute SP
EXEC [dbo].[Usp_Api_CloseDrs] 
    @DrsId = 8801, 
    @EndKm = 1500, 
    @UpdateBy = 1, 
    @XmlDocketDetails = @XmlData;

-- Check Results
PRINT '--- VERIFYING DRS DETAIL ---'
SELECT DrsId, DocketId, DeliveredPackages, ReceiverName, AmountCollected, IsClosed 
FROM CL_Drs_Detail WHERE DrsId = 8801 AND DocketId = 88001;

PRINT '--- VERIFYING DOCKET SUMMARY ---'
SELECT DocketId, DeliveredPackages, StatusId, StockType, ReceiverName 
FROM CL_Docket_Summary WHERE DocketId = 88001;

PRINT '--- VERIFYING COLLECTION HISTORY (FINANCIAL ALLOCATION) ---'
SELECT DrsId, DocketId, InvoiceId, PartId, CollectedAmount, FreightAllocated, BrokerageAllocated 
FROM CL_Drs_Collection_History WHERE DrsId = 8801 AND DocketId = 88001;

PRINT '--- VERIFYING DOCKET STATUS HISTORY ---'
SELECT TOP 1 * FROM CL_Docket_Status WHERE DocketId = 88001 ORDER BY EntryDate DESC;
GO
