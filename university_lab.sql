-- phpMyAdmin SQL Dump
-- version 5.2.0
-- https://www.phpmyadmin.net/
--
-- Хост: 127.0.0.1:3306
-- Время создания: Дек 07 2026 г., 11:35
-- Версия сервера: 8.0.30
-- Версия PHP: 8.1.9

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- База данных: `university_lab`
--

-- --------------------------------------------------------

--
-- Структура таблицы `пользователи`
--

CREATE TABLE `пользователи` (
  `код_пользователя` int NOT NULL,
  `фио` varchar(150) COLLATE utf8mb4_unicode_ci NOT NULL,
  `логин` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL,
  `пароль` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL,
  `код_роли` int NOT NULL,
  `инструктаж_тб` tinyint(1) DEFAULT '1'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Дамп данных таблицы `пользователи`
--

INSERT INTO `пользователи` (`код_пользователя`, `фио`, `логин`, `пароль`, `код_роли`, `инструктаж_тб`) VALUES
(1, 'Дониёрова Маржона Завкиддиновна', 'student', '1234', 1, 1),
(2, 'Левит Л.В.', 'teacher', '1234', 2, 1),
(3, 'Смирнов А.В.', 'head', '1234', 3, 1),
(4, 'Администратор Системы', 'admin', '1234', 4, 1);

-- --------------------------------------------------------

--
-- Структура таблицы `бронирование`
--

CREATE TABLE `бронирование` (
  `код_брони` int NOT NULL,
  `код_пользователя` int NOT NULL,
  `код_оборудования` int NOT NULL,
  `дата_брони` datetime DEFAULT CURRENT_TIMESTAMP,
  `статус_утверждения` varchar(50) COLLATE utf8mb4_unicode_ci DEFAULT 'На утверждении'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Дамп данных таблицы `бронирование`
--

INSERT INTO `бронирование` (`код_брони`, `код_пользователя`, `код_оборудования`, `дата_брони`, `статус_утверждения`) VALUES
(1, 1, 3, '2026-11-30 12:15:53', 'Утверждено'),
(2, 1, 5, '2026-12-07 11:30:07', 'На утверждении');

-- --------------------------------------------------------

--
-- Структура таблицы `лабораторные_задания`
--

CREATE TABLE `лабораторные_задания` (
  `код_задания` int NOT NULL,
  `название` varchar(150) COLLATE utf8mb4_unicode_ci NOT NULL,
  `описание` text COLLATE utf8mb4_unicode_ci,
  `код_лаборанта` int NOT NULL,
  `код_преподавателя` int NOT NULL,
  `результат_эксперимента` text COLLATE utf8mb4_unicode_ci,
  `статус` varchar(50) COLLATE utf8mb4_unicode_ci DEFAULT 'Выдано',
  `оценка` varchar(20) COLLATE utf8mb4_unicode_ci DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Дамп данных таблицы `лабораторные_задания`
--

INSERT INTO `лабораторные_задания` (`код_задания`, `название`, `описание`, `код_лаборанта`, `код_преподавателя`, `результат_эксперимента`, `статус`, `оценка`) VALUES
(1, 'Лабораторная работа №1: Измерение сигналов', 'Провести замеры с помощью осциллографа и записать данные.', 1, 2, 'успешно все', 'На проверке', '5'),
(2, 'Лабораторная работа №2: Анализ спектра', 'Исследовать частотные характеристики.', 1, 2, NULL, 'На проверке', NULL);

-- --------------------------------------------------------

--
-- Структура таблицы `оборудование`
--

CREATE TABLE `оборудование` (
  `код_оборудования` int NOT NULL,
  `наименование` varchar(150) COLLATE utf8mb4_unicode_ci NOT NULL,
  `инвентарный_номер` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL,
  `статус` varchar(50) COLLATE utf8mb4_unicode_ci DEFAULT 'Свободно'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Дамп данных таблицы `оборудование`
--

INSERT INTO `оборудование` (`код_оборудования`, `наименование`, `инвентарный_номер`, `статус`) VALUES
(1, 'Осциллограф цифровой Tektronix', 'ИНВ-1001', 'Свободно'),
(2, 'Лабораторный стенд №1 (Микроконтроллеры)', 'ИНВ-1002', 'Свободно'),
(3, 'Анализатор спектра Rigol', 'ИНВ-1003', 'Забронировано'),
(4, '4', 'ИНВ-1368', 'Свободно'),
(5, 'fjdkdogjdj', 'ИНВ-8335', 'Забронировано');

-- --------------------------------------------------------

--
-- Структура таблицы `роли`
--

CREATE TABLE `роли` (
  `код_роли` int NOT NULL,
  `название_роли` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Дамп данных таблицы `роли`
--

INSERT INTO `роли` (`код_роли`, `название_роли`) VALUES
(1, 'Лаборант (Студент/Аспирант)'),
(2, 'Преподаватель / Научный руководитель'),
(3, 'Заведующий лабораторией'),
(4, 'Администратор');

--
-- Индексы сохранённых таблиц
--

--
-- Индексы таблицы `пользователи`
--
ALTER TABLE `пользователи`
  ADD PRIMARY KEY (`код_пользователя`),
  ADD UNIQUE KEY `логин` (`логин`),
  ADD KEY `код_роли` (`код_роли`);

--
-- Индексы таблицы `бронирование`
--
ALTER TABLE `бронирование`
  ADD PRIMARY KEY (`код_брони`),
  ADD KEY `код_пользователя` (`код_пользователя`),
  ADD KEY `код_оборудования` (`код_оборудования`);

--
-- Индексы таблицы `лабораторные_задания`
--
ALTER TABLE `лабораторные_задания`
  ADD PRIMARY KEY (`код_задания`),
  ADD KEY `код_лаборанта` (`код_лаборанта`),
  ADD KEY `код_преподавателя` (`код_преподавателя`);

--
-- Индексы таблицы `оборудование`
--
ALTER TABLE `оборудование`
  ADD PRIMARY KEY (`код_оборудования`);

--
-- Индексы таблицы `роли`
--
ALTER TABLE `роли`
  ADD PRIMARY KEY (`код_роли`);

--
-- AUTO_INCREMENT для сохранённых таблиц
--

--
-- AUTO_INCREMENT для таблицы `пользователи`
--
ALTER TABLE `пользователи`
  MODIFY `код_пользователя` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- AUTO_INCREMENT для таблицы `бронирование`
--
ALTER TABLE `бронирование`
  MODIFY `код_брони` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=3;

--
-- AUTO_INCREMENT для таблицы `лабораторные_задания`
--
ALTER TABLE `лабораторные_задания`
  MODIFY `код_задания` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=3;

--
-- AUTO_INCREMENT для таблицы `оборудование`
--
ALTER TABLE `оборудование`
  MODIFY `код_оборудования` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=6;

--
-- AUTO_INCREMENT для таблицы `роли`
--
ALTER TABLE `роли`
  MODIFY `код_роли` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- Ограничения внешнего ключа сохраненных таблиц
--

--
-- Ограничения внешнего ключа таблицы `пользователи`
--
ALTER TABLE `пользователи`
  ADD CONSTRAINT `пользователи_ibfk_1` FOREIGN KEY (`код_роли`) REFERENCES `роли` (`код_роли`) ON DELETE CASCADE;

--
-- Ограничения внешнего ключа таблицы `бронирование`
--
ALTER TABLE `бронирование`
  ADD CONSTRAINT `бронирование_ibfk_1` FOREIGN KEY (`код_пользователя`) REFERENCES `пользователи` (`код_пользователя`) ON DELETE CASCADE,
  ADD CONSTRAINT `бронирование_ibfk_2` FOREIGN KEY (`код_оборудования`) REFERENCES `оборудование` (`код_оборудования`) ON DELETE CASCADE;

--
-- Ограничения внешнего ключа таблицы `лабораторные_задания`
--
ALTER TABLE `лабораторные_задания`
  ADD CONSTRAINT `лабораторные_задания_ibfk_1` FOREIGN KEY (`код_лаборанта`) REFERENCES `пользователи` (`код_пользователя`) ON DELETE CASCADE,
  ADD CONSTRAINT `лабораторные_задания_ibfk_2` FOREIGN KEY (`код_преподавателя`) REFERENCES `пользователи` (`код_пользователя`) ON DELETE CASCADE;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
