-- MRN-GODOWN
-- Run on MaterialProcessing before replacing the MRN forms.
-- One godown for the whole MRN. Blank means an old MRN: stock stays on Item (store).
IF COL_LENGTH('dbo.StoreInwardsPayment', 'GodownName') IS NULL
BEGIN
    ALTER TABLE dbo.StoreInwardsPayment ADD GodownName varchar(100) NULL;
END
