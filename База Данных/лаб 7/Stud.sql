--
-- PostgreSQL database dump
--

-- Dumped from database version 17.4
-- Dumped by pg_dump version 17.4

-- Started on 2025-03-29 20:09:39

SET statement_timeout = 0;
SET lock_timeout = 0;
SET idle_in_transaction_session_timeout = 0;
SET transaction_timeout = 0;
SET client_encoding = 'WIN1251';
SET standard_conforming_strings = on;
SELECT pg_catalog.set_config('search_path', '', false);
SET check_function_bodies = false;
SET xmloption = content;
SET client_min_messages = warning;
SET row_security = off;

--
-- TOC entry 4 (class 2615 OID 2200)
-- Name: public; Type: SCHEMA; Schema: -; Owner: pg_database_owner
--

CREATE SCHEMA public;


ALTER SCHEMA public OWNER TO pg_database_owner;

--
-- TOC entry 4938 (class 0 OID 0)
-- Dependencies: 4
-- Name: SCHEMA public; Type: COMMENT; Schema: -; Owner: pg_database_owner
--

COMMENT ON SCHEMA public IS 'standard public schema';


SET default_tablespace = '';

SET default_table_access_method = heap;

--
-- TOC entry 217 (class 1259 OID 33010)
-- Name:  Faculties; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public." Faculties" (
    "FacultyID " integer NOT NULL,
    "FacultyName" text NOT NULL,
    "Descript " text NOT NULL
);


ALTER TABLE public." Faculties" OWNER TO postgres;

--
-- TOC entry 219 (class 1259 OID 33024)
-- Name:  Sets; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public." Sets" (
    "SetID" integer NOT NULL,
    "SetName " text NOT NULL,
    "SetYear" integer NOT NULL,
    "SpecialtyID" integer NOT NULL
);


ALTER TABLE public." Sets" OWNER TO postgres;

--
-- TOC entry 218 (class 1259 OID 33017)
-- Name:  Specialities ; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public." Specialities " (
    "SpecialtyID " integer NOT NULL,
    "FacultyID" integer NOT NULL,
    "SpecialtyName" text NOT NULL,
    "SpecialtyCode" text,
    "Descript" text NOT NULL
);


ALTER TABLE public." Specialities " OWNER TO postgres;

--
-- TOC entry 220 (class 1259 OID 33031)
-- Name: Groups; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public."Groups" (
    "GroupID" integer NOT NULL,
    "SetID" integer NOT NULL,
    "GroupName" text NOT NULL,
    "TeachformID" integer NOT NULL
);


ALTER TABLE public."Groups" OWNER TO postgres;

--
-- TOC entry 221 (class 1259 OID 33038)
-- Name: Students; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public."Students" (
    "StudentID" integer NOT NULL,
    "GroupID" integer NOT NULL,
    "Surname" text NOT NULL,
    "Firstname" text NOT NULL,
    "Lastname" text NOT NULL,
    "Birthday" text NOT NULL,
    "Birthplace" text NOT NULL,
    "Phone" text NOT NULL,
    "Address" text NOT NULL
);


ALTER TABLE public."Students" OWNER TO postgres;

--
-- TOC entry 222 (class 1259 OID 33045)
-- Name: TeachForm; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public."TeachForm" (
    "TeachformID" integer NOT NULL,
    "Descript" text NOT NULL
);


ALTER TABLE public."TeachForm" OWNER TO postgres;

--
-- TOC entry 4927 (class 0 OID 33010)
-- Dependencies: 217
-- Data for Name:  Faculties; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public." Faculties" ("FacultyID ", "FacultyName", "Descript ") VALUES (12, 'матфак', '2');
INSERT INTO public." Faculties" ("FacultyID ", "FacultyName", "Descript ") VALUES (13, 'РГФ', '4');
INSERT INTO public." Faculties" ("FacultyID ", "FacultyName", "Descript ") VALUES (14, 'ХУД', '6');
INSERT INTO public." Faculties" ("FacultyID ", "FacultyName", "Descript ") VALUES (15, 'ФИЗ', '5');
INSERT INTO public." Faculties" ("FacultyID ", "FacultyName", "Descript ") VALUES (16, 'ФКТПМ', '3');


--
-- TOC entry 4929 (class 0 OID 33024)
-- Dependencies: 219
-- Data for Name:  Sets; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public." Sets" ("SetID", "SetName ", "SetYear", "SpecialtyID") VALUES (55, 'группа 5+', 2024, 36);
INSERT INTO public." Sets" ("SetID", "SetName ", "SetYear", "SpecialtyID") VALUES (54, 'группа 4+', 2023, 35);
INSERT INTO public." Sets" ("SetID", "SetName ", "SetYear", "SpecialtyID") VALUES (53, 'группа 3+', 2022, 33);
INSERT INTO public." Sets" ("SetID", "SetName ", "SetYear", "SpecialtyID") VALUES (52, 'группа 2+', 2021, 32);
INSERT INTO public." Sets" ("SetID", "SetName ", "SetYear", "SpecialtyID") VALUES (51, 'группа 1+', 2020, 31);


--
-- TOC entry 4928 (class 0 OID 33017)
-- Dependencies: 218
-- Data for Name:  Specialities ; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public." Specialities " ("SpecialtyID ", "FacultyID", "SpecialtyName", "SpecialtyCode", "Descript") VALUES (36, 16, 'нет математики', '40.03.01', 'Готовит юристов.');
INSERT INTO public." Specialities " ("SpecialtyID ", "FacultyID", "SpecialtyName", "SpecialtyCode", "Descript") VALUES (35, 15, 'лёгкая математика', '38.03.02', 'Готовит менеджеров.');
INSERT INTO public." Specialities " ("SpecialtyID ", "FacultyID", "SpecialtyName", "SpecialtyCode", "Descript") VALUES (33, 14, 'сложная математика', '38.03.01', 'Готовит экономистов.');
INSERT INTO public." Specialities " ("SpecialtyID ", "FacultyID", "SpecialtyName", "SpecialtyCode", "Descript") VALUES (32, 13, 'мало математики', '03.03.02', 'Готовит физиков-исследователей.');
INSERT INTO public." Specialities " ("SpecialtyID ", "FacultyID", "SpecialtyName", "SpecialtyCode", "Descript") VALUES (31, 12, 'много математики', '09.03.04', 'Готовит специалистов в области IT.');


--
-- TOC entry 4930 (class 0 OID 33031)
-- Dependencies: 220
-- Data for Name: Groups; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public."Groups" ("GroupID", "SetID", "GroupName", "TeachformID") VALUES (5, 55, 'y', 48);
INSERT INTO public."Groups" ("GroupID", "SetID", "GroupName", "TeachformID") VALUES (4, 54, 'e', 47);
INSERT INTO public."Groups" ("GroupID", "SetID", "GroupName", "TeachformID") VALUES (3, 53, 'f', 46);
INSERT INTO public."Groups" ("GroupID", "SetID", "GroupName", "TeachformID") VALUES (2, 52, 'q', 41);
INSERT INTO public."Groups" ("GroupID", "SetID", "GroupName", "TeachformID") VALUES (1, 51, 't', 45);


--
-- TOC entry 4931 (class 0 OID 33038)
-- Dependencies: 221
-- Data for Name: Students; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public."Students" ("StudentID", "GroupID", "Surname", "Firstname", "Lastname", "Birthday", "Birthplace", "Phone", "Address") VALUES (75, 5, 'Рубен', 'Рубинян', 'Аршакович', '2003-08-11', 'Гюмри', '+79622223344', 'ул. Баграмяна, 23');
INSERT INTO public."Students" ("StudentID", "GroupID", "Surname", "Firstname", "Lastname", "Birthday", "Birthplace", "Phone", "Address") VALUES (74, 4, 'Смирнов', 'Алексей', 'Владимирович', '2005-04-12', 'Ростов', '+79051112233', 'ул. Малышева, 1');
INSERT INTO public."Students" ("StudentID", "GroupID", "Surname", "Firstname", "Lastname", "Birthday", "Birthplace", "Phone", "Address") VALUES (73, 3, 'Сидрова', 'Анна', 'Сергеевна', '2007-04-30', 'Минск', '+79876543210', 'ул. Баумана, 5');
INSERT INTO public."Students" ("StudentID", "GroupID", "Surname", "Firstname", "Lastname", "Birthday", "Birthplace", "Phone", "Address") VALUES (72, 2, 'Петров', 'Петр', 'Петрович', '2006-07-22', 'Саратов', '+79217654321', 'Невский пр., 25');
INSERT INTO public."Students" ("StudentID", "GroupID", "Surname", "Firstname", "Lastname", "Birthday", "Birthplace", "Phone", "Address") VALUES (71, 1, 'Иванов', 'Иван', 'Иванович', '2005-03-10', 'Москва', '+79161234567', 'ул. Ленина, 10');


--
-- TOC entry 4932 (class 0 OID 33045)
-- Dependencies: 222
-- Data for Name: TeachForm; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public."TeachForm" ("TeachformID", "Descript") VALUES (46, 'Лекция');
INSERT INTO public."TeachForm" ("TeachformID", "Descript") VALUES (47, 'Семинар');
INSERT INTO public."TeachForm" ("TeachformID", "Descript") VALUES (48, 'Практическое занятие');
INSERT INTO public."TeachForm" ("TeachformID", "Descript") VALUES (45, 'Учёба');
INSERT INTO public."TeachForm" ("TeachformID", "Descript") VALUES (41, 'Работа');


--
-- TOC entry 4762 (class 2606 OID 33016)
-- Name:  Faculties  Faculties_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public." Faculties"
    ADD CONSTRAINT " Faculties_pkey" PRIMARY KEY ("FacultyID ");


--
-- TOC entry 4767 (class 2606 OID 33030)
-- Name:  Sets  Sets_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public." Sets"
    ADD CONSTRAINT " Sets_pkey" PRIMARY KEY ("SetID");


--
-- TOC entry 4764 (class 2606 OID 33023)
-- Name:  Specialities   Specialities _pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public." Specialities "
    ADD CONSTRAINT " Specialities _pkey" PRIMARY KEY ("SpecialtyID ");


--
-- TOC entry 4770 (class 2606 OID 33037)
-- Name: Groups Groups_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Groups"
    ADD CONSTRAINT "Groups_pkey" PRIMARY KEY ("GroupID");


--
-- TOC entry 4774 (class 2606 OID 33044)
-- Name: Students Students_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Students"
    ADD CONSTRAINT "Students_pkey" PRIMARY KEY ("StudentID");


--
-- TOC entry 4776 (class 2606 OID 33051)
-- Name: TeachForm TeachForm_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."TeachForm"
    ADD CONSTRAINT "TeachForm_pkey" PRIMARY KEY ("TeachformID");


--
-- TOC entry 4765 (class 1259 OID 33057)
-- Name: fki_f1; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX fki_f1 ON public." Specialities " USING btree ("FacultyID");


--
-- TOC entry 4771 (class 1259 OID 33063)
-- Name: fki_f2; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX fki_f2 ON public."Groups" USING btree ("SetID");


--
-- TOC entry 4772 (class 1259 OID 33079)
-- Name: fki_f3; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX fki_f3 ON public."Groups" USING btree ("TeachformID");


--
-- TOC entry 4768 (class 1259 OID 33085)
-- Name: fki_f5; Type: INDEX; Schema: public; Owner: postgres
--

CREATE INDEX fki_f5 ON public." Sets" USING btree ("SpecialtyID");


--
-- TOC entry 4777 (class 2606 OID 33052)
-- Name:  Specialities  f1; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public." Specialities "
    ADD CONSTRAINT f1 FOREIGN KEY ("FacultyID") REFERENCES public." Faculties"("FacultyID ") NOT VALID;


--
-- TOC entry 4781 (class 2606 OID 33064)
-- Name: Students f2; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Students"
    ADD CONSTRAINT f2 FOREIGN KEY ("GroupID") REFERENCES public."Groups"("GroupID") NOT VALID;


--
-- TOC entry 4779 (class 2606 OID 33069)
-- Name: Groups f2; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Groups"
    ADD CONSTRAINT f2 FOREIGN KEY ("SetID") REFERENCES public." Sets"("SetID") NOT VALID;


--
-- TOC entry 4780 (class 2606 OID 33074)
-- Name: Groups f3; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public."Groups"
    ADD CONSTRAINT f3 FOREIGN KEY ("TeachformID") REFERENCES public."TeachForm"("TeachformID") NOT VALID;


--
-- TOC entry 4778 (class 2606 OID 33080)
-- Name:  Sets f5; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public." Sets"
    ADD CONSTRAINT f5 FOREIGN KEY ("SpecialtyID") REFERENCES public." Specialities "("SpecialtyID ") NOT VALID;


-- Completed on 2025-03-29 20:09:39

--
-- PostgreSQL database dump complete
--

