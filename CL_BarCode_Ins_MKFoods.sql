--ver1.0 Trushar Patel On 26 July 2017 12:08  

--exec CL_BarCode_Ins 1556 ,'Docket'

CREATE PROCEDURE [dbo].[CL_BarCode_Ins]

    @DocumentId BIGINT,

    @documentType VARCHAR(15)

AS

--Declare @DocumentId bigint,  

--@fk_companyId varchar(15),  

--@documentType varchar(15)  

--Set @DocumentId = 1  

--Set @fk_companyId ='1'  

--set @documentType ='Docket'  



BEGIN



    DECLARE @PreYear VARCHAR(10),

            @PreMonth VARCHAR(10),

            @PreFix VARCHAR(10);

    DECLARE @MaxCount BIGINT,

            @CRecord BIGINT,

            @BarCodeFile VARCHAR(50),

            @barcodeId BIGINT;

    DECLARE @Fstr VARCHAR(10),

            @str VARCHAR(100),

            @barcodeIndex BIGINT,

            @DocketDate DATETIME,

            @DocketNo VARCHAR(20);

    SET @barcodeIndex = 0;



    SELECT @DocketDate = DocketDate,

           @DocketNo = DocketNo

    FROM CL_Docket

    WHERE DocketId = @DocumentId;



    SELECT @barcodeIndex = ISNULL(SUM(Quantity), 0)

    FROM dbo.CL_Docket_Invoice_Part

    WHERE DocketId = @DocumentId

          AND InvoiceId > 0;



    IF (@barcodeIndex = 0)

    BEGIN

        SELECT @DocumentId AS DocumentId,

               CAST(0 AS BIT) AS IsSuccessfull;

        RETURN;

    END;



    DELETE FROM CL_BarCode_Trn

    WHERE documentType = @documentType

          AND documentId = @DocumentId;



    DECLARE @TempBarCode TABLE

    (

        BarCode VARCHAR(20),

        BarCodeFile VARCHAR(50)

    );



    SET @PreYear = YEAR(@DocketDate);



    IF MONTH(@DocketDate) < 10

    BEGIN

        SET @PreMonth = '0' + CONVERT(VARCHAR, MONTH(@DocketDate));

    END;

    ELSE

    BEGIN

        SET @PreMonth = MONTH(@DocketDate);

    END;



    SET @PreYear = SUBSTRING(@PreYear, 3, 2);

    --Set @PreFix = @PreYear + @PreMonth+ convert(varchar, @DocumentId)  

    SET @PreFix = @DocketNo;



    SET @MaxCount = ISNULL(@MaxCount, 0);



    SET @CRecord = 1;

    --set @barcodeIndex= 0  

    WHILE @barcodeIndex >= @CRecord

    BEGIN

        SET @MaxCount = @MaxCount + 1;

        SET @Fstr = '0000';

        SET @str = CONVERT(VARCHAR, @MaxCount);



        SET @str = @PreFix + '-' + SUBSTRING(@Fstr, LEN(@str) + 1, LEN(@Fstr)) + @str;



        INSERT INTO @TempBarCode

        (

            BarCode,

            BarCodeFile

        )

        SELECT @str,

               @BarCodeFile;



        INSERT INTO CL_BarCode_Trn

        (

            documentId,

            documentType,

            BarCode,

            isUsed,

            sno

        )

        SELECT @DocumentId,

               @documentType,

               @str,

               0,

               @MaxCount;





        SET @CRecord = @CRecord + 1;

    END;



    SELECT @DocumentId AS DocumentId,

           CAST(1 AS BIT) AS IsSuccessfull;



END;

