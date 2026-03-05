/*
  =============================================================================
  Script de Carga de Datos Semilla - UTM Market 2025
  Tabla: [dbo].[Producto]
  Contexto: Mercado Minorista México 2025 (Brand Footprint & ANAM)
  =============================================================================
*/

SET NOCOUNT ON;
SET XACT_ABORT ON;

USE [develop-utm14];
GO

BEGIN TRANSACTION;
BEGIN TRY
    -- 1. Limpieza de datos previa (Idempotencia)
    -- Se usa DELETE para permitir el manejo manual de IDENTITY si existen FKs previas
    DELETE FROM [dbo].[DetalleVenta];
    DELETE FROM [dbo].[Producto];
    
    -- Reiniciar el contador de identidad
    DBCC CHECKIDENT ('[dbo].[Producto]', RESEED, 0);

    -- 2. Activación de inserción de identidad manual
    SET IDENTITY_INSERT [dbo].[Producto] ON;

    PRINT 'Iniciando carga de 250 productos de alta rotación...';


-- [001-050] Categor�a: REFRESCOS (25%) - Coca-Cola, Pepsi, Jarritos, Red Bull
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES
(1, 'Coca-Cola Original 600ml', '7501055300075', 'Coca-Cola', 19.50, 240),
(2, 'Coca-Cola Sin Az�car 600ml', '7501055310074', 'Coca-Cola', 18.00, 180),
(3, 'Pepsi Cola 600ml', '7501031300075', 'Pepsi', 17.50, 200),
(4, 'Jarritos Mandarina 2L', '7501026000072', 'Jarritos', 28.00, 120),
(5, 'Sidral Mundet 600ml', '7501055301270', 'Mundet', 18.50, 150),
(6, 'Red Bull Energy Drink 250ml', '9002490100070', 'Red Bull', 54.00, 80),
(7, 'Sprite Lim�n 600ml', '7501055303311', 'Sprite', 17.50, 140),
(8, 'Fanta Naranja 600ml', '7501055303106', 'Fanta', 17.50, 140),
(9, 'Pe�afiel Agua Mineral 600ml', '7501046500071', 'Pe�afiel', 16.00, 200),
(10, 'Topochico Agua Mineral 600ml', '7501055340071', 'Topochico', 21.00, 100),
(11, 'Delaware Punch 600ml', '7501055304004', 'Coca-Cola', 17.50, 90),
(12, '7Up Lima-Lim�n 600ml', '7501031301218', 'Pepsi', 17.50, 130),
(13, 'Mirinda Naranja 600ml', '7501031302307', 'Pepsi', 17.00, 120),
(14, 'Manzanita Sol 600ml', '7501031303403', 'Pepsi', 17.50, 110),
(15, 'Squirt Toronja 600ml', '7501046501238', 'Squirt', 18.00, 160),
(16, 'Boing Guayaba 500ml', '7501035000070', 'Boing', 15.50, 180),
(17, 'Jumex Mango 473ml', '7501013100075', 'Jumex', 17.00, 150),
(18, 'Pau Pau Fresa 250ml', '7501013101126', 'Jumex', 9.50, 300),
(19, 'Electrolit Coco 625ml', '7501013102208', 'Electrolit', 32.50, 100),
(20, 'Gatorade Ponche 600ml', '7501031304509', 'Gatorade', 29.50, 120),
(21, 'Coca-Cola 2.5L Retornable', '7501055350070', 'Coca-Cola', 34.00, 80),
(22, 'Coca-Cola 3L No Retornable', '7501055360079', 'Coca-Cola', 48.00, 60),
(23, 'Fanta 2L No Retornable', '7501055303120', 'Fanta', 28.00, 90),
(24, 'Sidral Mundet 2L No Ret.', '7501055301294', 'Mundet', 28.00, 85),
(25, 'Sprite 2L No Retornable', '7501055303342', 'Sprite', 28.00, 80),
(26, 'Pe�afiel Limonada 2L', '7501046503454', 'Pe�afiel', 26.50, 100),
(27, 'Bonafont Agua Natural 600ml', '7581040000075', 'Bonafont', 13.50, 400),
(28, 'Bonafont Agua Natural 1.5L', '7581040011118', 'Bonafont', 18.50, 200),
(29, 'Levit� Pepino Lim�n 1L', '7581040022220', 'Levit�', 21.00, 120),
(30, 'Ciel Agua Purificada 600ml', '7501055305001', 'Ciel', 12.50, 350),
(31, 'Ciel Agua Exprimida 1L', '7501055305117', 'Ciel', 17.50, 150),
(32, 'Vitaminwater XXX 500ml', '7501055306008', 'Vitaminwater', 35.00, 50),
(33, 'Monster Energy 473ml', '0708470000075', 'Monster', 49.50, 90),
(34, 'Predator Energy 473ml', '0708470011125', 'Predator', 25.00, 100),
(35, 'Vive 100 400ml', '7506161100075', 'Vive 100', 16.00, 150),
(36, 'Volt Yellow 473ml', '7503024800072', 'Volt', 22.00, 110),
(37, 'Amper Energy 473ml', '7501055307005', 'Amper', 20.00, 100),
(38, 'Fuze Tea Negro Durazno 600ml', '7501055308002', 'Fuze Tea', 18.50, 120),
(39, 'Lipton T� Lim�n 600ml', '7501031305605', 'Lipton', 18.00, 110),
(40, 'Arizona T� Verde 680ml', '6130087100075', 'Arizona', 18.00, 150),
(41, 'Jarritos Lima-Lim�n 600ml', '7501026001116', 'Jarritos', 14.50, 100),
(42, 'Jarritos Ponche 600ml', '7501026002229', 'Jarritos', 14.50, 90),
(43, 'Sangr�a Se�orial 600ml', '7501035003330', 'Se�orial', 17.50, 130),
(44, 'Yoli Lim�n 600ml', '7501055309009', 'Yoli', 17.00, 100),
(45, 'Escuis Hierro 600ml', '7501055311001', 'Escuis', 16.50, 80),
(46, 'Del Valle Naranja 413ml', '7501055312008', 'Del Valle', 16.50, 140),
(47, 'Del Valle Mango 413ml', '7501055313005', 'Del Valle', 16.50, 130),
(48, 'Del Valle Antiox 1L', '7501055314002', 'Del Valle', 28.50, 90),
(49, 'Santa Clara Leche Entera 1L', '7501055315009', 'Santa Clara', 32.00, 70),
(50, 'Santa Clara Chocolate 250ml', '7501055316006', 'Santa Clara', 14.50, 150);

-- [051-100] Categor�a: BOTANAS (20%) - Sabritas, Barcel, Marinela, Takis
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES
(51, 'Sabritas Sal 45g', '7501011100077', 'Sabritas', 24.50, 100),
(52, 'Ruffles Queso 50g', '7501011101128', 'Sabritas', 25.50, 120),
(53, 'Doritos Nacho 58g', '7501011102231', 'Sabritas', 26.00, 150),
(54, 'Cheetos Torciditos 52g', '7501011103344', 'Sabritas', 19.50, 180),
(55, 'Tostitos Salsa Verde 65g', '7501011104457', 'Sabritas', 28.00, 90),
(56, 'Takis Fuego 56g', '7501030400073', 'Barcel', 24.00, 200),
(57, 'Chips Jalape�o 42g', '7501030401124', 'Barcel', 26.50, 110),
(58, 'Runner Queso 50g', '7501030402237', 'Barcel', 19.00, 130),
(59, 'Hot Nuts Original 50g', '7501030403340', 'Barcel', 21.00, 160),
(60, 'Karameladas Pop 60g', '7501030404453', 'Barcel', 28.50, 80),
(61, 'Cacahuates Mafer Sal 65g', '7501011105560', 'Mafer', 32.00, 70),
(62, 'Churrumais 50g', '7501011106673', 'Sabritas', 15.00, 140),
(63, 'Frit-os Sal 55g', '7501011107786', 'Sabritas', 20.00, 110),
(64, 'Pake-T-Xo 65g', '7501011108899', 'Sabritas', 35.00, 100),
(65, 'Rancheritos 50g', '7501011109902', 'Sabritas', 19.50, 160),
(66, 'Takis Blue Heat 56g', '7501030405566', 'Barcel', 25.00, 140),
(67, 'Chips Sal de Mar 42g', '7501030406679', 'Barcel', 26.50, 90),
(68, 'Pop-Karamel 50g', '7501030407782', 'Barcel', 22.00, 100),
(69, 'Takis Original 56g', '7501030408895', 'Barcel', 23.00, 110),
(70, 'Big Mix Fiesta 65g', '7501030409908', 'Barcel', 32.50, 100),
(71, 'Galletas Gamsitas 45g', '7501030410010', 'Marinela', 18.50, 150),
(72, 'Principe de Marinela 50g', '7501030411123', 'Marinela', 21.00, 120),
(73, 'Triki Trakes 50g', '7501030412236', 'Marinela', 19.50, 130),
(74, 'Canelitas Marinela 60g', '7501030413349', 'Marinela', 20.00, 140),
(75, 'Polvorones Marinela 60g', '7501030414452', 'Marinela', 19.50, 120),
(76, 'Barritas Fresa 40g', '7501030415565', 'Marinela', 16.00, 200),
(77, 'Sponch 50g', '7501030416678', 'Marinela', 22.00, 100),
(78, 'Pinguinos 2 pack', '7501030417781', 'Marinela', 26.50, 150),
(79, 'Choco Roles 2 pack', '7501030418894', 'Marinela', 26.50, 130),
(80, 'Gansito 50g', '7501030419907', 'Marinela', 22.50, 250),
(81, 'Submarinos Vainilla 3 pack', '7501030420019', 'Marinela', 24.50, 110),
(82, 'Napolitano 50g', '7501030421122', 'Marinela', 20.00, 90),
(83, 'Bubu Lubu 35g', '7501030422235', 'Ricolino', 14.50, 300),
(84, 'Paleta Payaso 45g', '7501030423348', 'Ricolino', 24.00, 180),
(85, 'Panditas Cl�sicos 65g', '7501030424451', 'Ricolino', 21.50, 200),
(86, 'Kranky 50g', '7501030425564', 'Ricolino', 19.00, 150),
(87, 'Duvalin Trisabor 15g', '7501030426677', 'Ricolino', 6.50, 500),
(88, 'Bocadin 12g', '7501030427780', 'Ricolino', 4.50, 600),
(89, 'Kinder Sorpresa 20g', '7501030428893', 'Ferrero', 36.00, 100),
(90, 'Kinder Delice 39g', '7501030429906', 'Ferrero', 21.50, 180),
(91, 'Carlos V 18g', '7501030430018', 'Nestl�', 12.50, 300),
(92, 'Kit Kat 41g', '7501030431121', 'Nestl�', 26.00, 120),
(93, 'Snickers 52g', '7501030432234', 'Mars', 26.50, 150),
(94, 'M&Ms Chocolate 47g', '7501030433347', 'Mars', 27.50, 130),
(95, 'Milky Way 52g', '7501030434450', 'Mars', 26.50, 140),
(96, 'Pel�n Pelo Rico 30g', '7501030435563', 'Lorena', 14.00, 350),
(97, 'Skwinkles Rellenos 26g', '7501030436676', 'Lucas', 16.50, 200),
(98, 'Lucas Muecas Cereza 24g', '7501030437789', 'Lucas', 18.00, 150),
(99, 'Rockaleta Paleta 24g', '7501030438892', 'Sonrics', 11.50, 250),
(100, 'Mazapan de la Rosa 28g', '7501030439905', 'De la Rosa', 8.50, 500);

-- [101-150] Categor�a: L�CTEOS Y PANADER�A (30%) - Lala, Alpura, Bimbo, T�a Rosa
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES
(101, 'Lala Leche Entera 1L', '7501020000075', 'Lala', 29.50, 150),
(102, 'Lala Leche Deslactosada 1L', '7501020001111', 'Lala', 32.50, 120),
(103, 'Lala Yoghurt Bebible Fresa 220g', '7501020002227', 'Lala', 15.50, 200),
(104, 'Alpura Leche Entera 1L', '7501005000078', 'Alpura', 28.50, 140),
(105, 'Alpura Leche Deslactosada 1L', '7501005001112', 'Alpura', 31.50, 110),
(106, 'Danonino Fresa 42g', '7501005002228', 'Danone', 8.50, 300),
(107, 'Yoghurt Danone Natural 125g', '7501005003335', 'Danone', 12.00, 180),
(108, 'Yakult 80ml 5 Pack', '7501005004442', 'Yakult', 48.00, 90),
(109, 'Choco Milk Lata 400g', '7501005005559', 'Choco Milk', 78.00, 60),
(110, 'Nesquik Chocolate 400g', '7501005006666', 'Nestl�', 75.00, 65),
(111, 'Philadelphia Queso Crema 190g', '7501005007773', 'Philadelphia', 45.00, 80),
(112, 'Nido Kinder 1.5kg', '7501005008880', 'Nestl�', 320.00, 30),
(113, 'Bimbo Pan Blanco Grande 680g', '7501030000075', 'Bimbo', 54.00, 100),
(114, 'Bimbo Pan Integral Grande 680g', '7501030001119', 'Bimbo', 58.00, 80),
(115, 'Donas Bimbo 4 pack', '7501030002225', 'Bimbo', 26.50, 120),
(116, 'Conchas Bimbo 2 pack', '7501030003331', 'Bimbo', 24.50, 110),
(117, 'Roles Bimbo Canela 2 pack', '7501030004448', 'Bimbo', 26.00, 130),
(118, 'Medias Noches Bimbo 8 pack', '7501030005554', 'Bimbo', 45.00, 90),
(119, 'Pan Dulce Mantecadas 4 pack', '7501030006661', 'Bimbo', 32.00, 100),
(120, 'Tostado Cl�sico Bimbo 210g', '7501030007778', 'Bimbo', 38.00, 85),
(121, 'T�a Rosa Doraditas 110g', '7501030008885', 'T�a Rosa', 26.50, 110),
(122, 'T�a Rosa Banderillas 150g', '7501030009992', 'T�a Rosa', 28.50, 90),
(123, 'T�a Rosa Tortillinas 12 pack', '7501030010011', 'T�a Rosa', 32.00, 200),
(124, 'T�a Rosa Bigotes Chocolate 2 pack', '7501030011127', 'T�a Rosa', 26.00, 120),
(125, 'Wonder Pan Blanco 567g', '7501030012233', 'Wonder', 52.00, 70),
(126, 'Galletas Marias Gamesa 170g', '7501017000074', 'Gamesa', 18.50, 250),
(127, 'Galletas Saladitas Gamesa 186g', '7501017001110', 'Gamesa', 24.50, 180),
(128, 'Galletas Emperador Chocolate 101g', '7501017002223', 'Gamesa', 21.00, 150),
(129, 'Galletas Chokis 63g', '7501017003339', 'Gamesa', 19.50, 160),
(130, 'Galletas Mamut 44g', '7501017004445', 'Gamesa', 12.50, 300),
(131, 'Huevo Blanco 12 piezas', '7501017005551', 'San Juan', 42.00, 60),
(132, 'Nutri Leche 1L', '7501020003333', 'Nutri', 24.50, 200),
(133, 'Lala Margarina con Sal 90g', '7501020004449', 'Lala', 16.50, 150),
(134, 'Crema Lala 200ml', '7501020005555', 'Lala', 22.00, 130),
(135, 'Queso Panela Lala 200g', '7501020006661', 'Lala', 48.50, 70),
(136, 'Queso Oaxaca La Villita 200g', '7501020007777', 'La Villita', 62.00, 50),
(137, 'Mantequilla Gloria 90g', '7501020008883', 'Gloria', 28.50, 100),
(138, 'Nescaf� Cl�sico 42g', '7501059000075', 'Nescaf�', 42.00, 120),
(139, 'Coffee Mate 160g', '7501059001119', 'Nestl�', 38.50, 100),
(140, 'Leche Condensada La Lechera 375g', '7501059002225', 'Nestl�', 32.00, 140),
(141, 'Leche Evaporada Carnation 360g', '7501059003331', 'Nestl�', 26.50, 150),
(142, 'Media Crema Nestl� 190g', '7501059004447', 'Nestl�', 19.00, 160),
(143, 'Knorr Caldo de Pollo 8 cubos', '7501003000075', 'Knorr', 18.50, 250),
(144, 'Knorr Sopa de Munici�n 95g', '7501003001119', 'Knorr', 14.50, 200),
(145, 'Mayonesa McCormick con Lim�n 190g', '7501003002225', 'McCormick', 32.00, 120),
(146, 'At�n Herdez en Agua 130g', '7501003003331', 'Herdez', 24.50, 180),
(147, 'Salsa Valentina Amarilla 370ml', '7501003004447', 'Valentina', 18.50, 300),
(148, 'Salsa Catsup Del Fuerte 320g', '7501003005553', 'Del Fuerte', 22.00, 150),
(149, 'Chiles Jalape�os La Coste�a 220g', '7501003006669', 'La Coste�a', 16.50, 250),
(150, 'Frijoles Refritos Isadora 430g', '7501003007775', 'Isadora', 26.50, 180);

-- [151-200] Categor�a: HIGIENE Y LIMPIEZA (20%) - Colgate, Palmolive, Ariel, Zote
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES
(151, 'Colgate Triple Acci�n 75ml', '7501035000075', 'Colgate', 34.50, 150),
(152, 'Colgate Total 12 100ml', '7501035001119', 'Colgate', 62.00, 100),
(153, 'Palmolive Naturals Coco 150g', '7501035002225', 'Palmolive', 19.50, 200),
(154, 'Jab�n Zote Rosa 400g', '7501035003331', 'Zote', 28.50, 300),
(155, 'Jab�n Zote Blanco 400g', '7501035004447', 'Zote', 28.50, 250),
(156, 'Ariel Doble Poder 900g', '7501001000075', 'Ariel', 68.00, 120),
(157, 'Persil Gel Universal 1L', '7501001001111', 'Persil', 75.00, 80),
(158, 'Suavitel Fresca Primavera 800ml', '7501001002227', 'Suavitel', 42.00, 150),
(159, 'Downy Libre Enjuague 800ml', '7501001003333', 'Downy', 45.00, 140),
(160, 'Pinol El Original 1L', '7501001004449', 'Pinol', 32.50, 180),
(161, 'Fabuloso Fresca Lavanda 1L', '7501001005555', 'Fabuloso', 34.00, 160),
(162, 'Cloralex El Rendidor 950ml', '7501001006661', 'Cloralex', 24.50, 250),
(163, 'Salvo Lim�n L�quido 750ml', '7501001007777', 'Salvo', 48.00, 130),
(164, 'Axion Lim�n L�quido 750ml', '7501001008883', 'Axion', 46.50, 140),
(165, 'Saba Confort Ultra Invisible 10 pzas', '7501001009999', 'Saba', 38.00, 180),
(166, 'Kotex Nocturna con Alas 10 pzas', '7501001010001', 'Kotex', 42.00, 150),
(167, 'Panty Protectores Carefree 20 pzas', '7501001011117', 'Carefree', 32.50, 120),
(168, 'Rexona Original Aerosol 150ml', '7501001012223', 'Rexona', 64.00, 110),
(169, 'Dove Original Aerosol 150ml', '7501001013339', 'Dove', 68.00, 100),
(170, 'Gillette Prestobarba 3 2 pzas', '7501001014445', 'Gillette', 85.00, 90),
(171, 'Schick Quattro 4 2 pzas', '7501001015551', 'Schick', 78.00, 80),
(172, 'Sedal Shampoo Ceramidas 650ml', '7501001016667', 'Sedal', 72.00, 120),
(173, 'Head & Shoulders Limpieza 650ml', '7501001017773', 'H&S', 115.00, 90),
(174, 'Pantene Restauraci�n 650ml', '7501001018889', 'Pantene', 95.00, 80),
(175, 'Caprice Especialidades 750ml', '7501001019995', 'Caprice', 48.00, 130),
(176, 'Listerine Cool Mint 250ml', '7501001020007', 'Listerine', 65.00, 100),
(177, 'Papel Higi�nico Regio Luxury 4 rollos', '7501001021113', 'Regio', 48.50, 180),
(178, 'Papel Higi�nico Cottonelle Soft 4 rollos', '7501001022229', 'Cottonelle', 52.00, 160),
(179, 'Servilletas P�talo 100 pzas', '7501001023335', 'P�talo', 24.50, 200),
(180, 'Toallas de Papel Bounty 1 rollo', '7501001024441', 'Bounty', 38.00, 150),
(181, 'Pledge Multisuperficies 400ml', '7501001025557', 'Pledge', 75.00, 60),
(182, 'Glade Aerosol Lavanda 400ml', '7501001026663', 'Glade', 42.00, 140),
(183, 'Raid Casa y Jard�n 400ml', '7501001027779', 'Raid', 85.00, 90),
(184, 'Baygon Acci�n Total 400ml', '7501001028885', 'Baygon', 78.00, 80),
(185, 'Escoba El Castor', '7501001029991', 'Castor', 65.00, 50),
(186, 'Trapeador de Algod�n No. 12', '7501001030003', 'Gen�rico', 55.00, 60),
(187, 'Fibras Scotch-Brite 2 pzas', '7501001031119', '3M', 32.00, 200),
(188, 'Windex Limpiavidrios 500ml', '7501001032225', 'Windex', 48.00, 100),
(189, 'Harpic Ba�os Ultra 750ml', '7501001033331', 'Harpic', 52.00, 120),
(190, 'Mr. M�sculo Cocina 500ml', '7501001034447', 'SC Johnson', 48.50, 110),
(191, 'Jab�n Camay Cl�sico 150g', '7501001035553', 'Camay', 18.50, 180),
(192, 'Shampoo Savil� S�bila 750ml', '7501001036669', 'Savil�', 42.00, 140),
(193, 'Espuma de Afeitar Gillette 200ml', '7501001037775', 'Gillette', 78.00, 90),
(194, 'Desodorante Speed Stick 50g', '7501001038881', 'Speed Stick', 58.50, 100),
(195, 'Crema Nivea Tarro 200ml', '7501001039997', 'Nivea', 115.00, 70),
(196, 'Bloqueador Banana Boat 170ml', '7501001040009', 'Banana Boat', 245.00, 40),
(197, 'Cepillo Dental Oral-B Indicator', '7501001041115', 'Oral-B', 38.00, 150),
(198, 'Hilo Dental Colgate 25m', '7501001042221', 'Colgate', 45.00, 100),
(199, 'Gel Ego Black 500ml', '7501001043337', 'Ego', 38.00, 140),
(200, 'Laca Caprice 316ml', '7501001044443', 'Caprice', 62.00, 90);

-- [201-250] Categor�a: ABARROTES Y VARIOS (20%) - Aceite, Pastas, Ferreter�a, Pilas
INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES
(201, 'Aceite Vegetal Nutrioli 850ml', '7501001045556', 'Nutrioli', 48.50, 200),
(202, 'Aceite Vegetal Capullo 850ml', '7501001046662', 'Capullo', 52.00, 180),
(203, 'Arroz SOS Extra Blanco 900g', '7501001047778', 'SOS', 32.00, 150),
(204, 'Frijol Negro Verde Valle 900g', '7501001048884', 'Verde Valle', 45.00, 140),
(205, 'Lentejas Verde Valle 500g', '7501001049990', 'Verde Valle', 28.50, 120),
(206, 'Pasta La Moderna Spaghetti 200g', '7501001050002', 'La Moderna', 12.50, 300),
(207, 'Pasta La Moderna Codo No. 2 200g', '7501001051118', 'La Moderna', 12.50, 280),
(208, 'Pasta La Moderna Letra 200g', '7501001052224', 'La Moderna', 12.50, 250),
(209, 'Pur� de Tomate Del Fuerte 210g', '7501001053330', 'Del Fuerte', 10.50, 350),
(210, 'Salsa de Tomate Embasa 210g', '7501001054446', 'Embasa', 9.50, 300),
(211, 'Sal de Mesa La Fina 1kg', '7501001055552', 'La Fina', 18.50, 200),
(212, 'Az�car Zulka Morena 1kg', '7501001056668', 'Zulka', 34.00, 150),
(213, 'Miel Carlota 300g', '7501001057774', 'Carlota', 85.00, 80),
(214, 'Mermelada McCormick Fresa 270g', '7501001058880', 'McCormick', 42.00, 120),
(215, 'Crema de Cacahuate Aladino 450g', '7501001059996', 'Aladino', 75.00, 90),
(216, 'At�n Tuny en Aceite 130g', '7501001060008', 'Tuny', 22.50, 250),
(217, 'Sardinas en Tomate Pescador 425g', '7501001061114', 'Pescador', 38.00, 120),
(218, 'Elote Dorado Herdez 215g', '7501001062220', 'Herdez', 16.50, 180),
(219, 'Ch�charos con Zanahoria La Coste�a 215g', '7501001063336', 'La Coste�a', 15.50, 200),
(220, 'Vinagre Blanco La Coste�a 1L', '7501001064442', 'La Coste�a', 18.50, 150),
(221, 'Harina de Ma�z Maseca 1kg', '7501001065558', 'Maseca', 24.50, 250),
(222, 'Harina de Trigo San Antonio 1kg', '7501001066664', 'San Antonio', 22.00, 180),
(223, 'Panko Bimbo 175g', '7501001067770', 'Bimbo', 32.50, 100),
(224, 'Pan Molido Cl�sico Bimbo 210g', '7501001068886', 'Bimbo', 28.50, 140),
(225, 'Chocolate Abuelita 6 tablillas', '7501001069992', 'Nestl�', 92.00, 100),
(226, 'Chocolate Ibarra 6 tablillas', '7501001070004', 'Ibarra', 88.00, 90),
(227, 'Avena Quaker Instant�nea 400g', '7501001071110', 'Quaker', 45.00, 150),
(228, 'Cereal Zucaritas 300g', '7501001072226', 'Kelloggs', 68.00, 120),
(229, 'Cereal Corn Flakes 300g', '7501001073332', 'Kelloggs', 62.00, 110),
(230, 'Pilas Duracell AA 4 pzas', '7501001074448', 'Duracell', 145.00, 80),
(231, 'Pilas Energizer AAA 4 pzas', '7501001075554', 'Energizer', 138.00, 75),
(232, 'Encendedor Bic Maxi', '7501001076660', 'Bic', 24.50, 250),
(233, 'Cajetilla Marlboro Red 20s', '7501001077776', 'Marlboro', 82.00, 300),
(234, 'Cajetilla Pall Mall XL 20s', '7501001078882', 'Pall Mall', 72.00, 250),
(235, 'Veladora Limonera No. 1', '7501001079998', 'Faris', 22.00, 150),
(236, 'Foco LED 9W Philips', '7501001080000', 'Philips', 48.00, 100),
(237, 'Cinta Adhesiva Tuk 40m', '7501001081116', 'Tuk', 32.00, 80),
(238, 'Pegamento Kola Loka 2g', '7501001082222', 'Kola Loka', 28.50, 120),
(239, 'Esponja para Trastes Scotch-Brite', '7501001083338', '3M', 18.00, 200),
(240, 'Guantes de L�tex Vileda M', '7501001084444', 'Vileda', 35.00, 100),
(241, 'Shampoo para Auto Armor All 500ml', '7501001085550', 'Armor All', 85.00, 60),
(242, 'Windex Multisuperficies 500ml', '7501001086666', 'Windex', 52.00, 80),
(243, 'Cloro Blanqueador Los Arcos 1L', '7501001087772', 'Gen�rico', 14.50, 300),
(244, 'Detergente Roma 500g', '7501001088888', 'Corona', 24.50, 400),
(245, 'Detergente Foca L�quido 1L', '7501001089994', 'Corona', 38.00, 200),
(246, 'Suavizante Ensue�o 850ml', '7501001090006', 'Alen', 22.50, 250),
(247, 'Limpiador Flash Lavanda 1L', '7501001091112', 'Alen', 19.50, 300),
(248, 'Insecticida H24 Aerosol 400ml', '7501001092228', 'H24', 72.00, 120),
(249, 'Bolsas de Basura Camiseta 50 pzas', '7501001093334', 'Gen�rico', 45.00, 150),
(250, 'Carb�n Vegetal 3kg', '7501001094440', 'Gen�rico', 85.00, 60);

    -- 3. Desactivaci�n de inserci�n de identidad manual
    SET IDENTITY_INSERT [dbo].[Producto] OFF;

    -- 4. Reseeding para sincronizar el contador interno con el �ltimo ID insertado (250)
    DBCC CHECKIDENT ('[dbo].[Producto]', RESEED, 250);

    COMMIT TRANSACTION;
    PRINT 'Carga finalizada con �xito: 250 registros insertados.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    
    PRINT 'Error detectado en el proceso de seeding:';
    PRINT ERROR_MESSAGE();
    
    THROW;
END CATCH
GO

