-- MySQL dump 10.13  Distrib 8.0.19, for Win64 (x86_64)
--
-- Host: localhost    Database: demo_db
-- ------------------------------------------------------
-- Server version	5.5.5-10.4.32-MariaDB

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8mb4 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Table structure for table `compatibilidad_pareja`
--

DROP TABLE IF EXISTS `compatibilidad_pareja`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `compatibilidad_pareja` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `id_persona` int(11) NOT NULL,
  `nombre_pareja` varchar(100) NOT NULL,
  `id_signo_pareja` int(11) NOT NULL,
  `porcentaje_compatibilidad` int(11) NOT NULL,
  `user_create` int(11) NOT NULL,
  `user_update` int(11) DEFAULT NULL,
  `date_created` timestamp NOT NULL DEFAULT current_timestamp(),
  `date_update` timestamp NULL DEFAULT NULL ON UPDATE current_timestamp(),
  PRIMARY KEY (`id`),
  KEY `fk_compatibilidad_persona` (`id_persona`),
  KEY `fk_compatibilidad_signo` (`id_signo_pareja`),
  CONSTRAINT `fk_compatibilidad_persona` FOREIGN KEY (`id_persona`) REFERENCES `persona` (`id`),
  CONSTRAINT `fk_compatibilidad_signo` FOREIGN KEY (`id_signo_pareja`) REFERENCES `signo_zodiacal` (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=10 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `compatibilidad_pareja`
--

LOCK TABLES `compatibilidad_pareja` WRITE;
/*!40000 ALTER TABLE `compatibilidad_pareja` DISABLE KEYS */;
INSERT INTO `compatibilidad_pareja` VALUES (4,6,'Mateo',1,19,0,NULL,'2026-03-01 04:41:06',NULL),(5,7,'Sofía',8,35,0,NULL,'2026-03-01 04:41:49',NULL),(6,5,'Juan',10,84,0,NULL,'2026-03-01 04:47:54',NULL),(7,4,'Fernando',3,77,0,NULL,'2026-03-01 04:48:21',NULL),(8,3,'María',7,5,0,NULL,'2026-03-01 04:48:40',NULL),(9,8,'Lucía',2,65,0,NULL,'2026-03-01 04:49:31',NULL);
/*!40000 ALTER TABLE `compatibilidad_pareja` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `perfil_astrologico`
--

DROP TABLE IF EXISTS `perfil_astrologico`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `perfil_astrologico` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `id_persona` int(11) NOT NULL,
  `id_signo_zodiacal` int(11) NOT NULL,
  `user_create` int(11) NOT NULL,
  `user_update` int(11) DEFAULT NULL,
  `date_created` timestamp NOT NULL DEFAULT current_timestamp(),
  `date_update` timestamp NULL DEFAULT NULL ON UPDATE current_timestamp(),
  PRIMARY KEY (`id`),
  KEY `fk_perfil_persona` (`id_persona`),
  KEY `fk_perfil_signo` (`id_signo_zodiacal`),
  CONSTRAINT `fk_perfil_persona` FOREIGN KEY (`id_persona`) REFERENCES `persona` (`id`),
  CONSTRAINT `fk_perfil_signo` FOREIGN KEY (`id_signo_zodiacal`) REFERENCES `signo_zodiacal` (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=10 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `perfil_astrologico`
--

LOCK TABLES `perfil_astrologico` WRITE;
/*!40000 ALTER TABLE `perfil_astrologico` DISABLE KEYS */;
INSERT INTO `perfil_astrologico` VALUES (4,6,5,0,NULL,'2026-03-01 04:41:06',NULL),(5,7,12,0,NULL,'2026-03-01 04:41:49',NULL),(6,8,6,0,0,'2026-03-01 04:42:40','2026-03-01 04:49:31'),(7,5,4,0,NULL,'2026-03-01 04:47:54',NULL),(8,4,7,0,NULL,'2026-03-01 04:48:21',NULL),(9,3,11,0,NULL,'2026-03-01 04:48:40',NULL);
/*!40000 ALTER TABLE `perfil_astrologico` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `persona`
--

DROP TABLE IF EXISTS `persona`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `persona` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `id_tipo_documento` int(11) NOT NULL,
  `nombres` varchar(100) DEFAULT NULL,
  `apellido_paterno` varchar(100) DEFAULT NULL,
  `apellido_materno` varchar(100) DEFAULT NULL,
  `direccion` varchar(300) DEFAULT NULL,
  `telefono` varchar(30) DEFAULT NULL,
  `user_create` int(11) NOT NULL,
  `user_update` int(11) DEFAULT NULL,
  `date_created` timestamp NOT NULL DEFAULT current_timestamp(),
  `date_update` timestamp NULL DEFAULT NULL ON UPDATE current_timestamp(),
  PRIMARY KEY (`id`),
  KEY `fk_persona_tipo_documento` (`id_tipo_documento`),
  CONSTRAINT `fk_persona_tipo_documento` FOREIGN KEY (`id_tipo_documento`) REFERENCES `persona_tipo_documento` (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=9 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `persona`
--

LOCK TABLES `persona` WRITE;
/*!40000 ALTER TABLE `persona` DISABLE KEYS */;
INSERT INTO `persona` VALUES (1,1,'Jarem','Ponce','Otarola','Av. Buenos Aires','956435321',1,1,'2026-03-01 04:47:19',NULL),(2,2,'Val','Yupanqui','Serrano','Jr Moquegua','678543231',1,1,'2026-03-01 04:47:19',NULL),(3,3,'Kevin','Smith','Johnson','Miraflores Mz. B','999888777',0,0,'2026-03-01 04:47:19',NULL),(4,2,'Elena','Pinto','Gómez','Res. El Bosque Dpto 402','966554433',0,0,'2026-03-01 04:47:19',NULL),(5,1,'Rosa','Castillo','Flores','Urb. San Carlos Lote 4','933445566',0,0,'2026-03-01 04:47:19',NULL),(6,1,'Camila','Rojas','Vega','Av. Arequipa 1020','987654321',0,0,'2026-03-01 09:41:06',NULL),(7,2,'Diego','Torres','Silva','Calle Los Pinos 456','912345678',0,0,'2026-03-01 09:41:49',NULL),(8,1,'Luis','Quispe','Mamani','Jr. Huancayo 789','998877665',0,0,'2026-03-01 09:42:40',NULL);
/*!40000 ALTER TABLE `persona` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `persona_tipo_documento`
--

DROP TABLE IF EXISTS `persona_tipo_documento`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `persona_tipo_documento` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `codigo` varchar(20) NOT NULL,
  `descripcion` varchar(50) NOT NULL,
  `user_create` int(11) NOT NULL,
  `user_update` int(11) DEFAULT NULL,
  `date_created` timestamp NOT NULL DEFAULT current_timestamp(),
  `date_update` timestamp NULL DEFAULT NULL ON UPDATE current_timestamp(),
  PRIMARY KEY (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `persona_tipo_documento`
--

LOCK TABLES `persona_tipo_documento` WRITE;
/*!40000 ALTER TABLE `persona_tipo_documento` DISABLE KEYS */;
INSERT INTO `persona_tipo_documento` VALUES (1,'DNI','Documento Nacional de Identidad',1,1,'2026-02-28 07:18:44',NULL),(2,'CE','Carné de Extranjeria',1,1,'2026-02-28 07:18:44',NULL),(3,'PAS','Pasaporte',1,1,'2026-02-28 07:18:44',NULL);
/*!40000 ALTER TABLE `persona_tipo_documento` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `signo_zodiacal`
--

DROP TABLE IF EXISTS `signo_zodiacal`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `signo_zodiacal` (
  `id` int(11) NOT NULL AUTO_INCREMENT,
  `nombre` varchar(50) NOT NULL,
  `elemento` varchar(50) NOT NULL,
  `user_create` int(11) NOT NULL DEFAULT 1,
  `user_update` int(11) DEFAULT NULL,
  `date_created` timestamp NOT NULL DEFAULT current_timestamp(),
  `date_update` timestamp NULL DEFAULT NULL ON UPDATE current_timestamp(),
  PRIMARY KEY (`id`)
) ENGINE=InnoDB AUTO_INCREMENT=13 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `signo_zodiacal`
--

LOCK TABLES `signo_zodiacal` WRITE;
/*!40000 ALTER TABLE `signo_zodiacal` DISABLE KEYS */;
INSERT INTO `signo_zodiacal` VALUES (1,'Aries','Fuego',1,NULL,'2026-03-01 03:10:01',NULL),(2,'Tauro','Tierra',1,NULL,'2026-03-01 03:10:01',NULL),(3,'Géminis','Aire',1,NULL,'2026-03-01 03:10:01',NULL),(4,'Cáncer','Agua',1,NULL,'2026-03-01 03:10:01',NULL),(5,'Leo','Fuego',1,NULL,'2026-03-01 03:10:01',NULL),(6,'Virgo','Tierra',1,NULL,'2026-03-01 03:10:01',NULL),(7,'Libra','Aire',1,NULL,'2026-03-01 03:10:01',NULL),(8,'Escorpio','Agua',1,NULL,'2026-03-01 03:10:01',NULL),(9,'Sagitario','Fuego',1,NULL,'2026-03-01 03:10:01',NULL),(10,'Capricornio','Tierra',1,NULL,'2026-03-01 03:10:01',NULL),(11,'Acuario','Aire',1,NULL,'2026-03-01 03:10:01',NULL),(12,'Piscis','Agua',1,NULL,'2026-03-01 03:10:01',NULL);
/*!40000 ALTER TABLE `signo_zodiacal` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Dumping routines for database 'demo_db'
--
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-02-28 23:51:55
