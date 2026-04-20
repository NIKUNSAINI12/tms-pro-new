USE [MKFoods]
GO

-- Reset the collection history for this test to avoid carryover from previous attempts
DELETE FROM CL_Drs_Collection_History WHERE DrsId = 8801 AND DocketId = 88001;
UPDATE CL_Drs_Detail SET AmountCollected = 0, PendingAmount = 40770, IsClosed = 0 WHERE DrsId = 8801 AND DocketId = 88001;

DECLARE @XmlData XML = '
<DrsClose>
  <DrsId>8801</DrsId>
  <EndKm>1600</EndKm>
  <UpdateBy>1</UpdateBy>
  <DocketDetails>
    <DrsDocket>
      <DocketId>88001</DocketId>
      <DocketSuffix>.</DocketSuffix>
      <IsDelivered>1</IsDelivered>
      <DeliveredPackages>5</DeliveredPackages>
      <PersonName>Part-Wise Test Recipient</PersonName>
      <AmountCollected>40770</AmountCollected>
      <Latitude>28.6139</Latitude>
      <Longitude>77.2090</Longitude>
      <DeliverPart>
        <InvoiceId>10</InvoiceId>
        <PartId>1</PartId>
        <PartName>LED Monitor 32"</PartName>
        <TotalQty>3</TotalQty>
        <DeliveredQty>3</DeliveredQty>
        <CollectedAmount>24000</CollectedAmount>
      </DeliverPart>
      <DeliverPart>
        <InvoiceId>10</InvoiceId>
        <PartId>2</PartId>
        <PartName>Laser Printer</PartName>
        <TotalQty>2</TotalQty>
        <DeliveredQty>2</DeliveredQty>
        <CollectedAmount>15000</CollectedAmount>
      </DeliverPart>
    </DrsDocket>
  </DocketDetails>
</DrsClose>';

-- Execute SP
EXEC [dbo].[Usp_Api_CloseDrs] 
    @DrsId = 8801, 
    @EndKm = 1600, 
    @UpdateBy = 1, 
    @XmlDocketDetails = @XmlData;

-- Check Results
PRINT '--- VERIFYING DRS DETAIL (PENDING AMOUNT SHOULD BE ZERO) ---'
SELECT DrsId, DocketId, DeliveredPackages, AmountCollected, PendingAmount 
FROM CL_Drs_Detail WHERE DrsId = 8801 AND DocketId = 88001;

PRINT '--- VERIFYING COLLECTION HISTORY (CHARGES SHOULD BE DISTRIBUTED) ---'
SELECT DrsId, DocketId, InvoiceId, PartId, PartName, CollectedAmount, FreightAllocated, BrokerageAllocated 
FROM CL_Drs_Collection_History WHERE DrsId = 8801 AND DocketId = 88001;
GO
