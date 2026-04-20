USE [MKFoods]
GO

-- 1. PERFORM PARTIAL DELIVERY (1 OF 5 PKGS)
DECLARE @Xml XML = N'<DrsCloseRequestDto>
  <DrsId>8809</DrsId>
  <EndKm>9000</EndKm>
  <UpdateBy>1</UpdateBy>
  <DrsDocket>
    <DocketId>88009</DocketId>
    <IsDelivered>0</IsDelivered>
    <DeliveredPackages>1</DeliveredPackages>
    <AmountCollected>14000</AmountCollected>
    <ReceiverName>Final Logic Verifier</ReceiverName>
    <PartDeliveryReasonId>7_1</PartDeliveryReasonId>
    <Remark>Testing final proportional fix</Remark>
    <Latitude>28.6139</Latitude>
    <Longitude>77.2090</Longitude>
    <DeliverPart>
      <InvoiceId>15</InvoiceId>
      <PartId>1</PartId>
      <PartName>LED Monitor 32"</PartName>
      <CollectedAmount>14000</CollectedAmount>
      <DeliveredQty>1</DeliveredQty>
    </DeliverPart>
  </DrsDocket>
</DrsCloseRequestDto>';

EXEC [dbo].[Usp_Api_CloseDrs] 
    @DrsId = 8809, 
    @EndKm = 9000, 
    @UpdateBy = 1, 
    @XmlDocketDetails = @Xml;

-- 2. VERIFY THE MATH
PRINT '--- VERIFICATION RESULTS ---'
SELECT 
    DrsId, DocketId, DeliveredPackages, AmountCollected, PendingAmount 
FROM CL_Drs_Detail WHERE DrsId = 8809;

SELECT 
    InvoiceId, PartId, CollectedAmount, DeliveredQty, FreightAllocated, BrokerageAllocated 
FROM CL_Drs_Collection_History WHERE DrsId = 8809;
GO
