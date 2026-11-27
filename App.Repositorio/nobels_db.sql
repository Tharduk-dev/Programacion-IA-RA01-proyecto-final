-- --------------------------------------------------------
-- Host:                         192.168.100.214
-- Versión del servidor:         11.4.13-MariaDB-ubu2404 - mariadb.org binary distribution
-- SO del servidor:              debian-linux-gnu
-- HeidiSQL Versión:             12.5.0.6677
-- --------------------------------------------------------

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET NAMES utf8 */;
/*!50503 SET NAMES utf8mb4 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;


-- Volcando estructura de base de datos para nobels_db
CREATE DATABASE IF NOT EXISTS `nobels_db` /*!40100 DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_uca1400_ai_ci */;
USE `nobels_db`;

-- Volcando estructura para tabla nobels_db.Nobels
CREATE TABLE IF NOT EXISTS `Nobels` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `Anyo` int(11) NOT NULL,
  `Categoria` longtext NOT NULL,
  `Premio` longtext NOT NULL,
  `Motivacion` longtext DEFAULT NULL,
  `PorcentajePremio` longtext NOT NULL,
  `IdGalardonado` int(11) NOT NULL,
  `TipoGalardonado` longtext NOT NULL,
  `NombreCompleto` longtext NOT NULL,
  `FechaNacimiento` datetime(6) DEFAULT NULL,
  `CiudadNacimiento` longtext DEFAULT NULL,
  `PaisNacimiento` longtext DEFAULT NULL,
  `Sexo` longtext DEFAULT NULL,
  `NombreOrganizacion` longtext DEFAULT NULL,
  `CiudadOrganizacion` longtext DEFAULT NULL,
  `PaisOrganizacion` longtext DEFAULT NULL,
  `FechaMuerte` datetime(6) DEFAULT NULL,
  `CiudadMuerte` longtext DEFAULT NULL,
  `PaisMuerte` longtext DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=26 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_uca1400_ai_ci;

-- Volcando datos para la tabla nobels_db.Nobels: ~25 rows (aproximadamente)
INSERT INTO `Nobels` (`Id`, `Anyo`, `Categoria`, `Premio`, `Motivacion`, `PorcentajePremio`, `IdGalardonado`, `TipoGalardonado`, `NombreCompleto`, `FechaNacimiento`, `CiudadNacimiento`, `PaisNacimiento`, `Sexo`, `NombreOrganizacion`, `CiudadOrganizacion`, `PaisOrganizacion`, `FechaMuerte`, `CiudadMuerte`, `PaisMuerte`) VALUES
	(1, 1901, 'Chemistry', 'The Nobel Prize in Chemistry 1901', 'in recognition of the extraordinary services he has rendered by the discovery of the laws of chemical dynamics and osmotic pressure in solutions', '1/1', 160, 'Individual', 'Jacobus Henricus van \'t Hoff', '1852-08-30 00:00:00.000000', 'Rotterdam', 'Netherlands', 'Male', 'Berlin University', 'Berlin', 'Germany', '1911-03-01 00:00:00.000000', 'Berlin', 'Germany'),
	(2, 1901, 'Literature', 'The Nobel Prize in Literature 1901', 'in special recognition of his poetic composition, which gives evidence of lofty idealism, artistic perfection and a rare combination of the qualities of both heart and intellect', '1/1', 569, 'Individual', 'Sully Prudhomme', '1839-03-16 00:00:00.000000', 'Paris', 'France', 'Male', 'NA', 'NA', 'NA', '1907-09-07 00:00:00.000000', 'Châtenay', 'France'),
	(3, 1901, 'Medicine', 'The Nobel Prize in Physiology or Medicine 1901', 'for his work on serum therapy, especially its application against diphtheria, by which he has opened a new road in the domain of medical science and thereby placed in the hands of the physician a victorious weapon against illness and deaths', '1/1', 293, 'Individual', 'Emil Adolf von Behring', '1854-03-15 00:00:00.000000', 'Hansdorf (Lawice)', 'Prussia (Poland)', 'Male', 'Marburg University', 'Marburg', 'Germany', '1917-03-31 00:00:00.000000', 'Marburg', 'Germany'),
	(4, 1901, 'Peace', 'The Nobel Peace Prize 1901', 'NA', '1/2', 462, 'Individual', 'Jean Henry Dunant', '1828-05-08 00:00:00.000000', 'Geneva', 'Switzerland', 'Male', 'NA', 'NA', 'NA', '1910-10-30 00:00:00.000000', 'Heiden', 'Switzerland'),
	(5, 1901, 'Peace', 'The Nobel Peace Prize 1901', 'NA', '1/2', 463, 'Individual', 'Frédéric Passy', '1822-05-20 00:00:00.000000', 'Paris', 'France', 'Male', 'NA', 'NA', 'NA', '1912-06-12 00:00:00.000000', 'Paris', 'France'),
	(6, 1901, 'Physics', 'The Nobel Prize in Physics 1901', 'in recognition of the extraordinary services he has rendered by the discovery of the remarkable rays subsequently named after him', '1/1', 1, 'Individual', 'Wilhelm Conrad Röntgen', '1845-03-27 00:00:00.000000', 'Lennep (Remscheid)', 'Prussia (Germany)', 'Male', 'Munich University', 'Munich', 'Germany', '1923-02-10 00:00:00.000000', 'Munich', 'Germany'),
	(7, 2015, 'Literature', 'The Nobel Prize in Literature 2015', 'for her polyphonic writings, a monument to suffering and courage in our time', '1/1', 924, 'Individual', 'Svetlana Alexievich', '1948-05-31 00:00:00.000000', 'Ivano-Frankivsk', 'Ukraine', 'Female', 'NA', 'NA', 'NA', NULL, 'NA', 'NA'),
	(8, 2015, 'Medicine', 'The Nobel Prize in Physiology or Medicine 2015', 'for their discoveries concerning a novel therapy against infections caused by roundworm parasites', '1/4', 916, 'Individual', 'William C. Campbell', '1930-06-28 00:00:00.000000', 'Ramelton', 'Ireland', 'Male', 'Drew University', 'Madison, NJ', 'United States of America', NULL, 'NA', 'NA'),
	(9, 2015, 'Medicine', 'The Nobel Prize in Physiology or Medicine 2015', 'for their discoveries concerning a novel therapy against infections caused by roundworm parasites', '1/4', 917, 'Individual', 'Satoshi Ōmura', '1935-07-12 00:00:00.000000', 'Yamanashi Prefecture', 'Japan', 'Male', 'Kitasato University', 'Tokyo', 'Japan', NULL, 'NA', 'NA'),
	(10, 2015, 'Medicine', 'The Nobel Prize in Physiology or Medicine 2015', 'for her discoveries concerning a novel therapy against Malaria', '1/2', 918, 'Individual', 'Youyou Tu', '1930-12-30 00:00:00.000000', 'Zhejiang Ningbo', 'China', 'Female', 'China Academy of Traditional Chinese Medicine', 'Beijing', 'China', NULL, 'NA', 'NA'),
	(11, 2015, 'Peace', 'The Nobel Peace Prize 2015', 'for its decisive contribution to the building of a pluralistic democracy in Tunisia in the wake of the Jasmine Revolution of 2011', '1/1', 925, 'Organization', 'National Dialogue Quartet', NULL, 'NA', 'NA', 'NA', 'NA', 'NA', 'NA', NULL, 'NA', 'NA'),
	(12, 2015, 'Physics', 'The Nobel Prize in Physics 2015', 'for the discovery of neutrino oscillations, which shows that neutrinos have mass', '1/2', 919, 'Individual', 'Takaaki Kajita', '1959-03-09 00:00:00.000000', 'Higashimatsuyama', 'Japan', 'Male', 'University of Tokyo', 'Kashiwa', 'Japan', NULL, 'NA', 'NA'),
	(13, 2015, 'Physics', 'The Nobel Prize in Physics 2015', 'for the discovery of neutrino oscillations, which shows that neutrinos have mass', '1/2', 920, 'Individual', 'Arthur B. McDonald', '1943-08-29 00:00:00.000000', 'Sydney', 'Canada', 'Male', 'Queen\'s University', 'Kingston', 'Canada', NULL, 'NA', 'NA'),
	(14, 2016, 'Chemistry', 'The Nobel Prize in Chemistry 2016', 'for the design and synthesis of molecular machines', '1/3', 931, 'Individual', 'Jean-Pierre Sauvage', '1944-10-21 00:00:00.000000', 'Paris', 'France', 'Male', 'University of Strasbourg', 'Strasbourg', 'France', NULL, 'NA', 'NA'),
	(15, 2016, 'Chemistry', 'The Nobel Prize in Chemistry 2016', 'for the design and synthesis of molecular machines', '1/3', 932, 'Individual', 'Sir J. Fraser Stoddart', '1942-05-24 00:00:00.000000', 'Edinburgh', 'United Kingdom', 'Male', 'Northwestern University', 'Evanston, IL', 'United States of America', NULL, 'NA', 'NA'),
	(16, 2016, 'Chemistry', 'The Nobel Prize in Chemistry 2016', 'for the design and synthesis of molecular machines', '1/3', 933, 'Individual', 'Bernard L. Feringa', '1951-05-18 00:00:00.000000', 'Barger-Compascuum', 'Netherlands', 'Male', 'University of Groningen', 'Groningen', 'Netherlands', NULL, 'NA', 'NA'),
	(17, 2016, 'Economics', 'The Sveriges Riksbank Prize in Economic Sciences 2016', 'for their contributions to contract theory', '1/2', 935, 'Individual', 'Oliver Hart', '1948-10-09 00:00:00.000000', 'London', 'United Kingdom', 'Male', 'Harvard University', 'Cambridge, MA', 'United States of America', NULL, 'NA', 'NA'),
	(18, 2016, 'Economics', 'The Sveriges Riksbank Prize in Economic Sciences 2016', 'for their contributions to contract theory', '1/2', 936, 'Individual', 'Bengt Holmström', '1949-04-18 00:00:00.000000', 'Helsinki', 'Finland', 'Male', 'Massachusetts Institute of Technology (MIT)', 'Cambridge, MA', 'United States of America', NULL, 'NA', 'NA'),
	(19, 2016, 'Literature', 'The Nobel Prize in Literature 2016', 'for having created new poetic expressions within the great American song tradition', '1/1', 937, 'Individual', 'Bob Dylan', '1941-05-24 00:00:00.000000', 'Duluth, MN', 'United States of America', 'Male', 'NA', 'NA', 'NA', NULL, 'NA', 'NA'),
	(20, 2016, 'Medicine', 'The Nobel Prize in Physiology or Medicine 2016', 'for his discoveries of mechanisms for autophagy', '1/1', 927, 'Individual', 'Yoshinori Ohsumi', '1945-02-09 00:00:00.000000', 'Fukuoka', 'Japan', 'Male', 'Tokyo Institute of Technology', 'Tokyo', 'Japan', NULL, 'NA', 'NA'),
	(21, 2016, 'Peace', 'The Nobel Peace Prize 2016', 'for his resolute efforts to bring the country\'s more than 50-year-long civil war to an end', '1/1', 934, 'Individual', 'Juan Manuel Santos', '1951-08-10 00:00:00.000000', 'Bogotá', 'Colombia', 'Male', 'NA', 'NA', 'NA', NULL, 'NA', 'NA'),
	(22, 2016, 'Physics', 'The Nobel Prize in Physics 2016', 'for theoretical discoveries of topological phase transitions and topological phases of matter', '1/2', 928, 'Individual', 'David J. Thouless', '1934-09-21 00:00:00.000000', 'Bearsden', 'United Kingdom', 'Male', 'University of Washington', 'Seattle, WA', 'United States of America', NULL, 'NA', 'NA'),
	(23, 2016, 'Physics', 'The Nobel Prize in Physics 2016', 'for theoretical discoveries of topological phase transitions and topological phases of matter', '1/4', 929, 'Individual', 'F. Duncan M. Haldane', '1951-09-14 00:00:00.000000', 'London', 'United Kingdom', 'Male', 'Princeton University', 'Princeton, NJ', 'United States of America', NULL, 'NA', 'NA'),
	(24, 2016, 'Physics', 'The Nobel Prize in Physics 2016', 'for theoretical discoveries of topological phase transitions and topological phases of matter', '1/4', 930, 'Individual', 'J. Michael Kosterlitz', '1943-06-22 00:00:00.000000', 'Aberdeen', 'United Kingdom', 'Male', 'Brown University', 'Providence, RI', 'United States of America', NULL, 'NA', 'NA'),
	(25, 2026, 'Literature', 'Premio Nobel de Literatura', 'Por su extraordinaria contribución a la literatura.', '1/1', 9999, 'Individual', 'Juan Ejemplo', '1980-05-15 00:00:00.000000', 'Madrid', 'España', 'Male', NULL, NULL, NULL, NULL, NULL, NULL);

-- Volcando estructura para tabla nobels_db.Usuario
CREATE TABLE IF NOT EXISTS `Usuario` (
  `Id` varchar(255) NOT NULL,
  `Name` longtext NOT NULL,
  `Password` longtext NOT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_uca1400_ai_ci;

-- Volcando datos para la tabla nobels_db.Usuario: ~0 rows (aproximadamente)

-- Volcando estructura para tabla nobels_db.__EFMigrationsHistory
CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory` (
  `MigrationId` varchar(150) NOT NULL,
  `ProductVersion` varchar(32) NOT NULL,
  PRIMARY KEY (`MigrationId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_uca1400_ai_ci;

-- Volcando datos para la tabla nobels_db.__EFMigrationsHistory: ~2 rows (aproximadamente)
INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`) VALUES
	('20261117135000_InitialCreate', '9.0.0'),
	('20261127094940_usuario_table', '9.0.0');

/*!40103 SET TIME_ZONE=IFNULL(@OLD_TIME_ZONE, 'system') */;
/*!40101 SET SQL_MODE=IFNULL(@OLD_SQL_MODE, '') */;
/*!40014 SET FOREIGN_KEY_CHECKS=IFNULL(@OLD_FOREIGN_KEY_CHECKS, 1) */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40111 SET SQL_NOTES=IFNULL(@OLD_SQL_NOTES, 1) */;
