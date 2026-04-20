

-- Procedure: Usp_Api_UpdateDocket

-- NOTE: Missing in MKFoods

CREATE   PROCEDURE [dbo].[Usp_Api_UpdateDocket]

    @DocketNo       VARCHAR(50),

    @ConsignorId    BIGINT,

    @ConsignorName  NVARCHAR(200),

    @ConsigneeId    BIGINT,

    @ConsigneeName  NVARCHAR(200),

    @FromLocationId BIGINT,

    @FromCityId     BIGINT,

    @ToLocationId   BIGINT,

    @ToCityId       BIGINT,

    @ConsignorAddress1 NVARCHAR(500),

    @ConsignorPincode  NVARCHAR(20),

    @ConsignorCityId   BIGINT,

    @ConsigneeAddress1 NVARCHAR(500),

    @ConsigneePincode  NVARCHAR(20),

    @ConsigneeCityId   BIGINT,

    @NoofPkt        INT,

    @ActualWeight   DECIMAL(18,2),

    @PaybasId       BIGINT,

    @TransportModeId BIGINT,

    @UpdatedBy      BIGINT

AS

BEGIN

    SET NOCOUNT ON;

    -- Block update if docket is exactly Delivered (StatusId = 6)

    DECLARE @StatusId INT;

    SELECT @StatusId = ds.StatusId

    FROM dbo.CL_Docket d

    INNER JOIN dbo.CL_Docket_Summary ds ON ds.DocketId = d.DocketId

    WHERE d.DocketNo = @DocketNo AND ISNULL(d.IsCancel, 0) = 0;

    IF @StatusId IS NULL

    BEGIN

        SELECT 0 AS IsSuccessfull, 'Docket not found or cancelled.' AS ErrorMessage;

        RETURN;

    END

    IF @StatusId = 6

    BEGIN

        SELECT 0 AS IsSuccessfull, 'Cannot update a delivered docket.' AS ErrorMessage;

        RETURN;

    END

    DECLARE @DocketId BIGINT;

    SELECT @DocketId = DocketId FROM dbo.CL_Docket WHERE DocketNo = @DocketNo;

    -- Fallback LocationId because Quick Docket UI now uses City and Pincode instead of explicit Location dropdown

    DECLARE @ActualFromLocationId BIGINT = @FromLocationId;

    IF (@ActualFromLocationId = 0)

    BEGIN

        SELECT TOP 1 @ActualFromLocationId = LocationId FROM CL_Master_Location WHERE CityId = @FromCityId AND IsActive=1;

        IF (@ActualFromLocationId IS NULL OR @ActualFromLocationId = 0) SET @ActualFromLocationId = 1;

    END

    DECLARE @ActualToLocationId BIGINT = @ToLocationId;

    IF (@ActualToLocationId = 0)

    BEGIN

        SELECT TOP 1 @ActualToLocationId = LocationId FROM CL_Master_Location WHERE CityId = @ToCityId AND IsActive=1;

        IF (@ActualToLocationId IS NULL OR @ActualToLocationId = 0) SET @ActualToLocationId = 1;

    END

    -- Update CL_Docket main table

    UPDATE dbo.CL_Docket SET

        FromLocationId   = @ActualFromLocationId,

        ToLocationId     = @ActualToLocationId,

        FromCityId       = @FromCityId,

        ToCityId         = @ToCityId,

        TransportModeId  = @TransportModeId,

        PaybasId         = @PaybasId,

        Packages         = @NoofPkt,

        ActualWeight     = @ActualWeight,

        ChargedWeight    = @ActualWeight

    WHERE DocketId = @DocketId;

    -- Update CL_Docket_Detail (consignor / consignee names & details)

    UPDATE dbo.CL_Docket_Detail SET

        ConsignorId       = @ConsignorId,

        ConsignorName     = @ConsignorName,

        ConsignorAddress1 = @ConsignorAddress1,

        ConsignorPincode  = @ConsignorPincode,

        ConsignorCityId   = @ConsignorCityId,

        ConsigneeId       = @ConsigneeId,

        ConsigneeName     = @ConsigneeName,

        ConsigneeAddress1 = @ConsigneeAddress1,

        ConsigneePincode  = @ConsigneePincode,

        ConsigneeCityId   = @ConsigneeCityId

    WHERE DocketId = @DocketId;

    -- Update CL_Docket_Summary (keep packages/weights in sync)

    UPDATE dbo.CL_Docket_Summary SET

        Packages         = @NoofPkt,

        ActualWeight     = @ActualWeight,

        ChargedWeight    = @ActualWeight

    WHERE DocketId = @DocketId;

    SELECT 1 AS IsSuccessfull, 'Docket updated successfully.' AS ErrorMessage;

END



