-- =============================================
-- 1. Get Pending Tripsheets for Scanning
-- =============================================
USE [MKFoods]
GO

CREATE OR ALTER PROCEDURE [dbo].[Usp_Api_GetPendingTripsheetsForScanning]
    @UserId INT,
    @CompanyId INT,
    @LocationId INT,
    @DocumentType VARCHAR(20),
    @SearchText VARCHAR(50) = ''
AS
BEGIN
    SET NOCOUNT ON;

    IF @DocumentType = 'PRS'
    BEGIN
        SELECT 
            H.PrsId AS Id,
            H.PrsNo AS DocumentNo,
            ISNULL(H.VehicleNo, '') AS VehicleNo,
            CONVERT(VARCHAR, H.PrsDate, 126) AS DocumentDate,
            (SELECT COUNT(*) FROM CL_Prs_Detail PD WHERE PD.PrsId = H.PrsId) AS TotalDockets,
            ISNULL((SELECT SUM(D.Packages) FROM CL_Docket D INNER JOIN CL_Prs_Detail PD ON D.DocketId = PD.DocketId WHERE PD.PrsId = H.PrsId), 0) AS TotalPackages,
            ISNULL((SELECT SUM(Cast(D.ChargedWeight as float)) FROM CL_Docket D INNER JOIN CL_Prs_Detail PD ON D.DocketId = PD.DocketId WHERE PD.PrsId = H.PrsId), 0) AS TotalWeight,
            'PRS' AS DocumentType,
            '' AS RouteName,
            '' AS DriverName,
            STUFF((SELECT DISTINCT ', ' + Det.ConsignorName FROM CL_Prs_Detail PD INNER JOIN CL_Docket_Detail Det ON Det.DocketId = PD.DocketId WHERE PD.PrsId = H.PrsId FOR XML PATH('')), 1, 2, '') AS ConsignorName,
            STUFF((SELECT DISTINCT ', ' + Det.ConsigneeName FROM CL_Prs_Detail PD INNER JOIN CL_Docket_Detail Det ON Det.DocketId = PD.DocketId WHERE PD.PrsId = H.PrsId FOR XML PATH('')), 1, 2, '') AS ConsigneeName,
            CAST(CASE WHEN (SELECT COUNT(*) FROM CL_BarCode_Trn B JOIN CL_Docket D ON D.DocketId = B.documentId JOIN CL_Prs_Detail DD ON DD.DocketId = D.DocketId WHERE DD.PrsId = H.PrsId) > 0 
                AND (SELECT COUNT(*) FROM CL_BarCode_Scanning S WHERE S.DocumentId = H.PrsId AND S.DocumentType = 'PRS') 
                >= (SELECT COUNT(*) FROM CL_BarCode_Trn B JOIN CL_Docket D ON D.DocketId = B.documentId JOIN CL_Prs_Detail DD ON DD.DocketId = D.DocketId WHERE DD.PrsId = H.PrsId) 
            THEN 1 ELSE 0 END AS BIT) AS IsScanned
        FROM CL_Prs_Header H
        WHERE H.IsCancel = 0
          AND (@SearchText = '' OR H.PrsNo LIKE '%' + @SearchText + '%')
        ORDER BY H.PrsDate DESC
    END
    ELSE IF @DocumentType = 'DRS'
    BEGIN
        SELECT 
            H.DrsId AS Id,
            H.DrsNo AS DocumentNo,
            ISNULL(H.VehicleNo, '') AS VehicleNo,
            CONVERT(VARCHAR, H.DrsDate, 126) AS DocumentDate,
            (SELECT COUNT(*) FROM CL_Drs_Detail DD WHERE DD.DrsId = H.DrsId) AS TotalDockets,
            ISNULL((SELECT SUM(D.Packages) FROM CL_Docket D INNER JOIN CL_Drs_Detail DD ON D.DocketId = DD.DocketId WHERE DD.DrsId = H.DrsId), 0) AS TotalPackages,
            ISNULL((SELECT SUM(Cast(D.ChargedWeight as float)) FROM CL_Docket D INNER JOIN CL_Drs_Detail DD ON D.DocketId = DD.DocketId WHERE DD.DrsId = H.DrsId), 0) AS TotalWeight,
            'DRS' AS DocumentType,
            '' AS RouteName,
            ISNULL(H.FirstDriverName, '') AS DriverName,
            STUFF((SELECT DISTINCT ', ' + Det.ConsignorName FROM CL_Drs_Detail DD INNER JOIN CL_Docket_Detail Det ON Det.DocketId = DD.DocketId WHERE DD.DrsId = H.DrsId FOR XML PATH('')), 1, 2, '') AS ConsignorName,
            STUFF((SELECT DISTINCT ', ' + Det.ConsigneeName FROM CL_Drs_Detail DD INNER JOIN CL_Docket_Detail Det ON Det.DocketId = DD.DocketId WHERE DD.DrsId = H.DrsId FOR XML PATH('')), 1, 2, '') AS ConsigneeName,
            CAST(CASE WHEN (SELECT COUNT(*) FROM CL_BarCode_Trn B JOIN CL_Docket D ON D.DocketId = B.documentId JOIN CL_Drs_Detail DD ON DD.DocketId = D.DocketId WHERE DD.DrsId = H.DrsId) > 0 
                AND (SELECT COUNT(*) FROM CL_BarCode_Scanning S WHERE S.DocumentId = H.DrsId AND S.DocumentType = 'DRS') 
                >= (SELECT COUNT(*) FROM CL_BarCode_Trn B JOIN CL_Docket D ON D.DocketId = B.documentId JOIN CL_Drs_Detail DD ON DD.DocketId = D.DocketId WHERE DD.DrsId = H.DrsId) 
            THEN 1 ELSE 0 END AS BIT) AS IsScanned
        FROM CL_Drs_Header H
        WHERE H.IsCancel = 0
          AND (@SearchText = '' OR H.DrsNo LIKE '%' + @SearchText + '%')
        ORDER BY H.DrsDate DESC
    END
    ELSE IF @DocumentType = 'LS'
    BEGIN
        SELECT 
            H.LoadingSheetId AS Id,
            H.LoadingSheetNo AS DocumentNo,
            '' AS VehicleNo,
            CONVERT(VARCHAR, H.LoadingSheetDate, 126) AS DocumentDate,
            (SELECT COUNT(*) FROM CL_LoadingSheet_Detail LD WHERE LD.LoadingSheetId = H.LoadingSheetId) AS TotalDockets,
            ISNULL((SELECT SUM(D.Packages) FROM CL_Docket D INNER JOIN CL_LoadingSheet_Detail LD ON D.DocketId = LD.DocketId WHERE LD.LoadingSheetId = H.LoadingSheetId), 0) AS TotalPackages,
            ISNULL((SELECT SUM(Cast(D.ChargedWeight as float)) FROM CL_Docket D INNER JOIN CL_LoadingSheet_Detail LD ON D.DocketId = LD.DocketId WHERE LD.LoadingSheetId = H.LoadingSheetId), 0) AS TotalWeight,
            'LS' AS DocumentType,
            '' AS RouteName,
            '' AS DriverName,
            STUFF((SELECT DISTINCT ', ' + Det.ConsignorName FROM CL_LoadingSheet_Detail LD INNER JOIN CL_Docket_Detail Det ON Det.DocketId = LD.DocketId WHERE LD.LoadingSheetId = H.LoadingSheetId FOR XML PATH('')), 1, 2, '') AS ConsignorName,
            STUFF((SELECT DISTINCT ', ' + Det.ConsigneeName FROM CL_LoadingSheet_Detail LD INNER JOIN CL_Docket_Detail Det ON Det.DocketId = LD.DocketId WHERE LD.LoadingSheetId = H.LoadingSheetId FOR XML PATH('')), 1, 2, '') AS ConsigneeName,
            CAST(CASE WHEN (SELECT COUNT(*) FROM CL_BarCode_Trn B JOIN CL_Docket D ON D.DocketId = B.documentId JOIN CL_LoadingSheet_Detail LD ON LD.DocketId = D.DocketId WHERE LD.LoadingSheetId = H.LoadingSheetId) > 0 
                AND (SELECT COUNT(*) FROM CL_BarCode_Scanning S WHERE S.DocumentId = H.LoadingSheetId AND S.DocumentType = 'LS') 
                >= (SELECT COUNT(*) FROM CL_BarCode_Trn B JOIN CL_Docket D ON D.DocketId = B.documentId JOIN CL_LoadingSheet_Detail LD ON LD.DocketId = D.DocketId WHERE LD.LoadingSheetId = H.LoadingSheetId) 
            THEN 1 ELSE 0 END AS BIT) AS IsScanned
        FROM CL_LoadingSheet_Header H
        WHERE H.IsCancel = 0
          AND (@SearchText = '' OR H.LoadingSheetNo LIKE '%' + @SearchText + '%')
        ORDER BY H.LoadingSheetDate DESC
    END
    ELSE IF @DocumentType = 'STOCK'
    BEGIN
        SELECT 
            H.ThcId AS Id,
            H.ThcNo AS DocumentNo,
            ISNULL(H.VehicleNo, '') AS VehicleNo,
            CONVERT(VARCHAR, H.ThcDate, 126) AS DocumentDate,
            (SELECT COUNT(*) FROM CL_Thc_Docket_Detail TD WHERE TD.ThcId = H.ThcId) AS TotalDockets,
            ISNULL((SELECT SUM(D.Packages) FROM CL_Docket D INNER JOIN CL_Thc_Docket_Detail TD ON D.DocketId = TD.DocketId WHERE TD.ThcId = H.ThcId), 0) AS TotalPackages,
            ISNULL((SELECT SUM(Cast(D.ChargedWeight as float)) FROM CL_Docket D INNER JOIN CL_Thc_Docket_Detail TD ON D.DocketId = TD.DocketId WHERE TD.ThcId = H.ThcId), 0) AS TotalWeight,
            'STOCK' AS DocumentType,
            '' AS RouteName,
            ISNULL(H.FirstDriverName, '') AS DriverName,
            '' AS ConsignorName,
            '' AS ConsigneeName,
            CAST(CASE WHEN (SELECT COUNT(*) FROM CL_BarCode_Trn B JOIN CL_Docket D ON D.DocketId = B.documentId JOIN CL_Thc_Docket_Detail TD ON TD.DocketId = D.DocketId WHERE TD.ThcId = H.ThcId) > 0 
                AND (SELECT COUNT(*) FROM CL_BarCode_Scanning S WHERE S.DocumentId = H.ThcId AND S.DocumentType = 'STOCK') 
                >= (SELECT COUNT(*) FROM CL_BarCode_Trn B JOIN CL_Docket D ON D.DocketId = B.documentId JOIN CL_Thc_Docket_Detail TD ON TD.DocketId = D.DocketId WHERE TD.ThcId = H.ThcId) 
            THEN 1 ELSE 0 END AS BIT) AS IsScanned
        FROM CL_Thc_Header H
        WHERE H.IsCancel = 0
          AND (@SearchText = '' OR H.ThcNo LIKE '%' + @SearchText + '%')
        ORDER BY H.ThcDate DESC
    END
END
GO

-- =============================================
-- 2. Get Barcodes for a Tripsheet
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[Usp_Api_GetTripsheetBarcodes]
    @DocumentId BIGINT,
    @DocumentType VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    IF @DocumentType = 'PRS'
    BEGIN
        SELECT 
            B.BarCode AS BarCodeNo,
            D.DocketNo AS CNoteNo,
            ISNULL(CAST(B.sno AS INT), 1) AS TotalBox,
            CASE WHEN EXISTS (
                SELECT 1 FROM CL_BarCode_Scanning S 
                WHERE S.BarCode = B.BarCode 
                  AND S.DocumentId = @DocumentId 
                  AND S.DocumentType = 'PRS'
            ) THEN 1 ELSE 0 END AS IsScanned
        FROM CL_BarCode_Trn B
        INNER JOIN CL_Docket D ON D.DocketId = B.documentId
        INNER JOIN CL_Prs_Detail PD ON PD.DocketId = D.DocketId
        WHERE PD.PrsId = @DocumentId
    END
    ELSE IF @DocumentType = 'DRS'
    BEGIN
        SELECT 
            B.BarCode AS BarCodeNo,
            D.DocketNo AS CNoteNo,
            ISNULL(CAST(B.sno AS INT), 1) AS TotalBox,
            CASE WHEN EXISTS (
                SELECT 1 FROM CL_BarCode_Scanning S 
                WHERE S.BarCode = B.BarCode 
                  AND S.DocumentId = @DocumentId 
                  AND S.DocumentType = 'DRS'
            ) THEN 1 ELSE 0 END AS IsScanned
        FROM CL_BarCode_Trn B
        INNER JOIN CL_Docket D ON D.DocketId = B.documentId
        INNER JOIN CL_Drs_Detail DD ON DD.DocketId = D.DocketId
        WHERE DD.DrsId = @DocumentId
    END
    ELSE IF @DocumentType = 'LS'
    BEGIN
        SELECT 
            B.BarCode AS BarCodeNo,
            D.DocketNo AS CNoteNo,
            ISNULL(CAST(B.sno AS INT), 1) AS TotalBox,
            CASE WHEN EXISTS (
                SELECT 1 FROM CL_BarCode_Scanning S 
                WHERE S.BarCode = B.BarCode 
                  AND S.DocumentId = @DocumentId 
                  AND S.DocumentType = 'LS'
            ) THEN 1 ELSE 0 END AS IsScanned
        FROM CL_BarCode_Trn B
        INNER JOIN CL_Docket D ON D.DocketId = B.documentId
        INNER JOIN CL_LoadingSheet_Detail LD ON LD.DocketId = D.DocketId
        WHERE LD.LoadingSheetId = @DocumentId
    END
    ELSE IF @DocumentType = 'STOCK'
    BEGIN
        SELECT 
            B.BarCode AS BarCodeNo,
            D.DocketNo AS CNoteNo,
            ISNULL(CAST(B.sno AS INT), 1) AS TotalBox,
            CASE WHEN EXISTS (
                SELECT 1 FROM CL_BarCode_Scanning S 
                WHERE S.BarCode = B.BarCode 
                  AND S.DocumentId = @DocumentId 
                  AND S.DocumentType = 'STOCK'
            ) THEN 1 ELSE 0 END AS IsScanned
        FROM CL_BarCode_Trn B
        INNER JOIN CL_Docket D ON D.DocketId = B.documentId
        INNER JOIN CL_Thc_Docket_Detail TD ON TD.DocketId = D.DocketId
        WHERE TD.ThcId = @DocumentId
    END
END
GO
