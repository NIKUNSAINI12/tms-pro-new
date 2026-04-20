-- Insert dummy parts for DocketId=234 (D-00000063, DRS 48), InvoiceId=1
DELETE FROM CL_Docket_Invoice_Part WHERE DocketId IN (234, 218);

INSERT INTO CL_Docket_Invoice_Part (DocketId, InvoiceId, PartId, PartName, Quantity, PartAmount, IsCod, PackingTypeId, ReferenceNo)
VALUES
-- D-00000063 (DocketId 234) — 4 different parts
(234, 1, 1, 'Dell Laptop 15 inch',     2.000,  85000.00, 0, 1, 'REF-L001'),
(234, 1, 2, 'Laptop Carry Bag',        2.000,   1500.00, 0, 2, 'REF-B001'),
(234, 1, 3, 'Wireless Mouse',          5.000,    750.00, 0, 3, 'REF-M001'),
(234, 1, 4, 'USB-C Charging Adapter',  3.000,    950.00, 0, 3, 'REF-A001'),

-- D-00000058 (DocketId 218) — 3 different parts
(218, 1, 1, 'Office Chair (Ergonomic)', 1.000,  12000.00, 0, 1, 'REF-C001'),
(218, 1, 2, 'Study Table 4x2 ft',       1.000,   8500.00, 0, 1, 'REF-T001'),
(218, 1, 3, 'Monitor Stand Adjustable', 2.000,   2200.00, 0, 2, 'REF-MS01');

SELECT DocketId, PartId, PartName, Quantity FROM CL_Docket_Invoice_Part ORDER BY DocketId, PartId;
