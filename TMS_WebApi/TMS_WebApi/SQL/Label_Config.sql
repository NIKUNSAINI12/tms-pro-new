IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CL_Label_Config]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[CL_Label_Config](
        [ConfigId] [int] IDENTITY(1,1) NOT NULL,
        [UserId] [bigint] NOT NULL,
        [CompanyId] [int] NOT NULL,
        
        [LogoSpace] [int] DEFAULT 50,
        
        -- Barcode
        [BarcodeX] [int] DEFAULT 140,
        [BarcodeY] [int] DEFAULT 10,
        [BarcodeHeight] [int] DEFAULT 60,
        [BarcodeWidth] [int] DEFAULT 3,
        
        -- Barcode Text
        [BarcodeTextX] [int] DEFAULT 180,
        [BarcodeTextY] [int] DEFAULT 80,
        
        -- Metadata (Date, Pkgs, Mode)
        [DateX] [int] DEFAULT 20,
        [DateY] [int] DEFAULT 125,
        [PkgsX] [int] DEFAULT 150,
        [PkgsY] [int] DEFAULT 125,
        [ModeX] [int] DEFAULT 250,
        [ModeY] [int] DEFAULT 125,
        
        -- Cities
        [CityOriginX] [int] DEFAULT 20,
        [CityOriginY] [int] DEFAULT 170,
        [CityDestX] [int] DEFAULT 200,
        [CityDestY] [int] DEFAULT 170,
        
        -- Parties
        [CnorX] [int] DEFAULT 20,
        [CnorY] [int] DEFAULT 215,
        [CneeX] [int] DEFAULT 20,
        [CneeY] [int] DEFAULT 260,
        
        -- Box Around Content
        [BoxX] [int] DEFAULT 10,
        [BoxY] [int] DEFAULT 50,
        [BoxWidth] [int] DEFAULT 580,
        [BoxHeight] [int] DEFAULT 300,
        
        -- Global Offsets
        [GlobalX] [int] DEFAULT 20,
        [GlobalY] [int] DEFAULT 0,
        
        -- Footer
        [FooterX] [int] DEFAULT 300,
        [FooterY] [int] DEFAULT 340,
        [FooterText] [nvarchar](200) DEFAULT 'THANK YOU - POWERED BY TMS',
        
        [EntryDate] [datetime] DEFAULT GETDATE(),
        PRIMARY KEY CLUSTERED ([ConfigId] ASC)
    )
END
GO

-- STORED PROCEDURE TO GET USER CONFIG
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Usp_Api_GetLabelConfig]') AND type in (N'P', N'PC'))
    DROP PROCEDURE [dbo].[Usp_Api_GetLabelConfig]
GO

CREATE PROCEDURE [dbo].[Usp_Api_GetLabelConfig]
    @UserId bigint,
    @CompanyId int
AS
BEGIN
    IF EXISTS (SELECT 1 FROM CL_Label_Config WHERE UserId = @UserId AND CompanyId = @CompanyId)
    BEGIN
        -- Return this user's saved config
        SELECT TOP 1 * FROM CL_Label_Config 
        WHERE UserId = @UserId AND CompanyId = @CompanyId
        ORDER BY EntryDate DESC
    END
    ELSE IF EXISTS (SELECT 1 FROM CL_Label_Config WHERE CompanyId = @CompanyId)
    BEGIN
        -- Fallback to the most recently saved config from anyone in the same company
        SELECT TOP 1 * FROM CL_Label_Config 
        WHERE CompanyId = @CompanyId
        ORDER BY EntryDate DESC
    END
    ELSE
    BEGIN
        -- No config in DB at all — return user's proven working defaults
        SELECT 
            0 as ConfigId, @UserId as UserId, @CompanyId as CompanyId,
            0   as LogoSpace,
            95  as BarcodeX,  20  as BarcodeY,  70 as BarcodeHeight, 3 as BarcodeWidth,
            150 as BarcodeTextX, 100 as BarcodeTextY,
            80  as DateX,  130 as DateY,
            215 as PkgsX,  130 as PkgsY,
            340 as ModeX,  130 as ModeY,
            145 as CityOriginX, 165 as CityOriginY,
            230 as CityDestX,   165 as CityDestY,
            10  as CnorX,  205 as CnorY,
            10  as CneeX,  240 as CneeY,
            5   as BoxX,   5   as BoxY, 460 as BoxWidth, 320 as BoxHeight,
            0   as GlobalX, 145 as GlobalY,
            -5  as FooterX, 285 as FooterY, 'THANK YOU - TMS' as FooterText
    END
END
GO

-- STORED PROCEDURE TO SAVE USER CONFIG
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Usp_Api_SaveLabelConfig]') AND type in (N'P', N'PC'))
    DROP PROCEDURE [dbo].[Usp_Api_SaveLabelConfig]
GO

CREATE PROCEDURE [dbo].[Usp_Api_SaveLabelConfig]
    @UserId bigint,
    @CompanyId int,
    @LogoSpace int,
    @BarcodeX int, @BarcodeY int, @BarcodeHeight int, @BarcodeWidth int,
    @BarcodeTextX int, @BarcodeTextY int,
    @DateX int, @DateY int, @PkgsX int, @PkgsY int, @ModeX int, @ModeY int,
    @CityOriginX int, @CityOriginY int, @CityDestX int, @CityDestY int,
    @CnorX int, @CnorY int, @CneeX int, @CneeY int,
    @BoxX int, @BoxY int, @BoxWidth int, @BoxHeight int,
    @GlobalX int, @GlobalY int,
    @FooterX int, @FooterY int, @FooterText nvarchar(200)
AS
BEGIN
    IF EXISTS (SELECT 1 FROM CL_Label_Config WHERE UserId = @UserId AND CompanyId = @CompanyId)
    BEGIN
        UPDATE CL_Label_Config
        SET 
            LogoSpace = @LogoSpace,
            BarcodeX = @BarcodeX, BarcodeY = @BarcodeY, BarcodeHeight = @BarcodeHeight, BarcodeWidth = @BarcodeWidth,
            BarcodeTextX = @BarcodeTextX, BarcodeTextY = @BarcodeTextY,
            DateX = @DateX, DateY = @DateY, PkgsX = @PkgsX, PkgsY = @PkgsY, ModeX = @ModeX, ModeY = @ModeY,
            CityOriginX = @CityOriginX, CityOriginY = @CityOriginY, CityDestX = @CityDestX, CityDestY = @CityDestY,
            CnorX = @CnorX, CnorY = @CnorY, CneeX = @CneeX, CneeY = @CneeY,
            BoxX = @BoxX, BoxY = @BoxY, BoxWidth = @BoxWidth, BoxHeight = @BoxHeight,
            GlobalX = @GlobalX, GlobalY = @GlobalY,
            FooterX = @FooterX, FooterY = @FooterY, FooterText = @FooterText
        WHERE UserId = @UserId AND CompanyId = @CompanyId
    END
    ELSE
    BEGIN
        INSERT INTO CL_Label_Config (
            UserId, CompanyId, LogoSpace,
            BarcodeX, BarcodeY, BarcodeHeight, BarcodeWidth,
            BarcodeTextX, BarcodeTextY,
            DateX, DateY, PkgsX, PkgsY, ModeX, ModeY,
            CityOriginX, CityOriginY, CityDestX, CityDestY,
            CnorX, CnorY, CneeX, CneeY,
            BoxX, BoxY, BoxWidth, BoxHeight,
            GlobalX, GlobalY,
            FooterX, FooterY, FooterText
        )
        VALUES (
            @UserId, @CompanyId, @LogoSpace,
            @BarcodeX, @BarcodeY, @BarcodeHeight, @BarcodeWidth,
            @BarcodeTextX, @BarcodeTextY,
            @DateX, @DateY, @PkgsX, @PkgsY, @ModeX, @ModeY,
            @CityOriginX, @CityOriginY, @CityDestX, @CityDestY,
            @CnorX, @CnorY, @CneeX, @CneeY,
            @BoxX, @BoxY, @BoxWidth, @BoxHeight,
            @GlobalX, @GlobalY,
            @FooterX, @FooterY, @FooterText
        )
    END
END
GO
