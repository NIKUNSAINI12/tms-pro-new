--ver1.0 Trushar Patel On 26 July 2017 12:08

--exec Usp_MasterBins_GetAll

CREATE PROCEDURE [dbo].[CL_BarCode_Ins]

	@DocumentId bigint,

	@documentType varchar(15)

AS

--Declare @DocumentId bigint,

--@fk_companyId varchar(15),

--@documentType varchar(15)

--Set @DocumentId = 1

--Set @fk_companyId ='1'

--set @documentType ='Docket'



    BEGIN



	Declare @PreYear varchar(10), @PreMonth varchar(10), @PreFix varchar(20)

	Declare @MaxCount bigint, @CRecord bigint, @BarCodeFile varchar(50), @barcodeId bigint 

	Declare @Fstr varchar(10), @str varchar(100), @barcodeIndex bigint, @DocketDate datetime, @DocketNo varchar(20)

	set @barcodeIndex= 0



	select @DocketDate = DocketDate, @DocketNo = DocketNo from CL_Docket where DocketId = @DocumentId



	select @barcodeIndex = sum(Packages) from CL_Docket_Invoice where DocketId = @DocumentId



	delete from CL_BarCode_Trn where documentType = @documentType And documentId = @DocumentId



	Declare @TempBarCode table

	(

	  BarCode varchar(20),

      BarCodeFile varchar(50)

	)



	Set @PreYear = year(@DocketDate) 



	if month(@DocketDate) < 10

	begin

		Set @PreMonth = '0'+ convert(varchar, month(@DocketDate)) 

	End

	else

	begin

		Set @PreMonth = month(@DocketDate) 

	End



	Set @PreYear = SUBSTRING(@PreYear, 3, 2)

	--Set @PreFix = @PreYear + @PreMonth+ convert(varchar, @DocumentId)

		Set @PreFix = @DocketNo



	Set @MaxCount = isnull(@MaxCount,0)



	Set @CRecord = 1

	--set @barcodeIndex= 0

	while @barcodeIndex >=  @CRecord

	Begin

	    Set @MaxCount = @MaxCount + 1

		Set @Fstr ='0000'

		Set @str = Convert(varchar, @MaxCount)



		Set @str = @PreFix +'-'+ SUBSTRING(@Fstr, len(@str)+1, len(@Fstr))+ @str



		Insert Into @TempBarCode(BarCode, BarCodeFile)

		Select @str, @BarCodeFile



		Insert Into CL_BarCode_Trn (documentId, documentType, BarCode, isUsed, sno)

		Select @DocumentId, @documentType, @str,  0, @MaxCount





		Set @CRecord = @CRecord + 1

	End



	Select @DocumentId AS DocumentId, cast(1 as bit) AS IsSuccessfull



    END
