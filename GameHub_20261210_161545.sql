--
-- PostgreSQL database dump
--

\restrict JJWagPQNbjgWIdi8AGAirlbkFL19fh0YTgvXapEq0zpWAl9tsz19VCZR8qLIdq9

-- Dumped from database version 18.6
-- Dumped by pg_dump version 18.0

SET statement_timeout = 0;
SET lock_timeout = 0;
SET idle_in_transaction_session_timeout = 0;
SET transaction_timeout = 0;
SET client_encoding = 'UTF8';
SET standard_conforming_strings = on;
SELECT pg_catalog.set_config('search_path', '', false);
SET check_function_bodies = false;
SET xmloption = content;
SET client_min_messages = warning;
SET row_security = off;

--
-- Name: aktifcalisankontrol(); Type: FUNCTION; Schema: public; Owner: postgres
--

CREATE FUNCTION public.aktifcalisankontrol() RETURNS trigger
    LANGUAGE plpgsql
    AS $$
DECLARE
    calisan_aktif BOOLEAN;
BEGIN
    SELECT AktifMi
    INTO calisan_aktif
    FROM Calisanlar
    WHERE CalisanID = NEW.CalisanID;

    IF calisan_aktif = FALSE THEN
        RAISE EXCEPTION 'Pasif calisan satis yapamaz!';
    END IF;

    RETURN NEW;
END;
$$;


ALTER FUNCTION public.aktifcalisankontrol() OWNER TO postgres;

--
-- Name: aktifurunlerigetir(); Type: FUNCTION; Schema: public; Owner: postgres
--

CREATE FUNCTION public.aktifurunlerigetir() RETURNS TABLE(urunid integer, urunadi character varying, satisfiyati numeric, stokmiktari integer)
    LANGUAGE plpgsql
    AS $$
BEGIN
    RETURN QUERY
    SELECT
        u.UrunID,
        u.UrunAdi,
        u.SatisFiyati,
        u.StokMiktari
    FROM Urunler u
    WHERE u.AktifMi = TRUE;
END;
$$;


ALTER FUNCTION public.aktifurunlerigetir() OWNER TO postgres;

--
-- Name: istasyondurumunukontrolet(); Type: FUNCTION; Schema: public; Owner: postgres
--

CREATE FUNCTION public.istasyondurumunukontrolet() RETURNS trigger
    LANGUAGE plpgsql
    AS $$
DECLARE
    istasyon_durumu VARCHAR(20);
BEGIN
    SELECT Durum
    INTO istasyon_durumu
    FROM Istasyonlar
    WHERE IstasyonID = NEW.IstasyonID;

    IF istasyon_durumu IS DISTINCT FROM 'Aktif' THEN
        RAISE EXCEPTION 'Aktif olmayan istasyona rezervasyon yapilamaz!';
    END IF;

    RETURN NEW;
END;
$$;


ALTER FUNCTION public.istasyondurumunukontrolet() OWNER TO postgres;

--
-- Name: kayittarihinikoru(); Type: FUNCTION; Schema: public; Owner: postgres
--

CREATE FUNCTION public.kayittarihinikoru() RETURNS trigger
    LANGUAGE plpgsql
    AS $$
BEGIN
    NEW.KayitTarihi := OLD.KayitTarihi;
    RETURN NEW;
END;
$$;


ALTER FUNCTION public.kayittarihinikoru() OWNER TO postgres;

--
-- Name: musteriuyeliklerinigetir(integer); Type: FUNCTION; Schema: public; Owner: postgres
--

CREATE FUNCTION public.musteriuyeliklerinigetir(p_musteriid integer) RETURNS TABLE(uyelikid integer, uyelikadi character varying, baslangictarihi date, bitistarihi date, durum character varying)
    LANGUAGE plpgsql
    AS $$
BEGIN
    RETURN QUERY
    SELECT
        u.UyelikID,
        ut.UyelikAdi,
        u.BaslangicTarihi,
        u.BitisTarihi,
        u.Durum
    FROM Uyelikler u
    INNER JOIN UyelikTurleri ut
        ON u.UyelikTuruID = ut.UyelikTuruID
    WHERE u.MusteriID = p_MusteriID;
END;
$$;


ALTER FUNCTION public.musteriuyeliklerinigetir(p_musteriid integer) OWNER TO postgres;

--
-- Name: negatifstokengelle(); Type: FUNCTION; Schema: public; Owner: postgres
--

CREATE FUNCTION public.negatifstokengelle() RETURNS trigger
    LANGUAGE plpgsql
    AS $$
BEGIN
    IF NEW.StokMiktari < 0 THEN
        RAISE EXCEPTION 'Stok miktari negatif olamaz!';
    END IF;

    RETURN NEW;
END;
$$;


ALTER FUNCTION public.negatifstokengelle() OWNER TO postgres;

--
-- Name: satistoplamihesapla(integer); Type: FUNCTION; Schema: public; Owner: postgres
--

CREATE FUNCTION public.satistoplamihesapla(p_satisid integer) RETURNS numeric
    LANGUAGE plpgsql
    AS $$
DECLARE
    toplam NUMERIC(10,2);
BEGIN
    SELECT COALESCE(SUM(Miktar * BirimFiyat), 0)
    INTO toplam
    FROM SatisDetaylari
    WHERE SatisID = p_SatisID;

    RETURN toplam;
END;
$$;


ALTER FUNCTION public.satistoplamihesapla(p_satisid integer) OWNER TO postgres;

--
-- Name: toplamstokmiktari(); Type: FUNCTION; Schema: public; Owner: postgres
--

CREATE FUNCTION public.toplamstokmiktari() RETURNS integer
    LANGUAGE plpgsql
    AS $$
DECLARE
    toplam INTEGER;
BEGIN
    SELECT COALESCE(SUM(StokMiktari), 0)
    INTO toplam
    FROM Urunler;

    RETURN toplam;
END;
$$;


ALTER FUNCTION public.toplamstokmiktari() OWNER TO postgres;

SET default_tablespace = '';

SET default_table_access_method = heap;

--
-- Name: bakimkayitlari; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.bakimkayitlari (
    bakimid integer NOT NULL,
    istasyonid integer NOT NULL,
    calisanid integer,
    baslangictarihi timestamp without time zone NOT NULL,
    bitistarihi timestamp without time zone,
    aciklama character varying(300) NOT NULL,
    durum character varying(20) DEFAULT 'Planlandı'::character varying NOT NULL,
    CONSTRAINT chk_bakim_durum CHECK (((durum)::text = ANY ((ARRAY['Planlandı'::character varying, 'Devam Ediyor'::character varying, 'Tamamlandı'::character varying, 'İptal Edildi'::character varying])::text[]))),
    CONSTRAINT chk_bakim_tarih CHECK (((bitistarihi IS NULL) OR (bitistarihi > baslangictarihi)))
);


ALTER TABLE public.bakimkayitlari OWNER TO postgres;

--
-- Name: bakimkayitlari_bakimid_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public.bakimkayitlari ALTER COLUMN bakimid ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public.bakimkayitlari_bakimid_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: bilgisayarlar; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.bilgisayarlar (
    istasyonid integer NOT NULL,
    islemci character varying(100) NOT NULL,
    ramgb integer NOT NULL,
    ekrankarti character varying(100) NOT NULL,
    CONSTRAINT chk_bilgisayar_ram CHECK ((ramgb > 0))
);


ALTER TABLE public.bilgisayarlar OWNER TO postgres;

--
-- Name: calisanlar; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.calisanlar (
    calisanid integer NOT NULL,
    ad character varying(50) NOT NULL,
    soyad character varying(50) NOT NULL,
    telefon character varying(20),
    gorev character varying(50) NOT NULL,
    isebaslamatarihi date NOT NULL,
    aktifmi boolean DEFAULT true NOT NULL
);


ALTER TABLE public.calisanlar OWNER TO postgres;

--
-- Name: calisanlar_calisanid_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public.calisanlar ALTER COLUMN calisanid ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public.calisanlar_calisanid_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: calisanvardiyalari; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.calisanvardiyalari (
    calisanvardiyaid integer NOT NULL,
    calisanid integer NOT NULL,
    vardiyaid integer NOT NULL,
    tarih date NOT NULL
);


ALTER TABLE public.calisanvardiyalari OWNER TO postgres;

--
-- Name: calisanvardiyalari_calisanvardiyaid_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public.calisanvardiyalari ALTER COLUMN calisanvardiyaid ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public.calisanvardiyalari_calisanvardiyaid_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: iadekayitlari; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.iadekayitlari (
    iadeid integer NOT NULL,
    satisdetayid integer NOT NULL,
    calisanid integer NOT NULL,
    iadetarihi timestamp without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    miktar integer NOT NULL,
    iadenedeni character varying(250) NOT NULL,
    iadetutari numeric(10,2) NOT NULL,
    CONSTRAINT chk_iade_miktar CHECK ((miktar > 0)),
    CONSTRAINT chk_iade_nedeni CHECK ((TRIM(BOTH FROM iadenedeni) <> ''::text)),
    CONSTRAINT chk_iade_tutar CHECK ((iadetutari >= (0)::numeric))
);


ALTER TABLE public.iadekayitlari OWNER TO postgres;

--
-- Name: iadekayitlari_iadeid_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public.iadekayitlari ALTER COLUMN iadeid ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public.iadekayitlari_iadeid_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: iadeodemeleri; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.iadeodemeleri (
    iadeodemeid integer NOT NULL,
    odemeid integer NOT NULL,
    calisanid integer NOT NULL,
    iadetutari numeric(10,2) NOT NULL,
    iadetarihi timestamp without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    iadenedeni character varying(250) NOT NULL,
    CONSTRAINT chk_iade_odeme_nedeni CHECK ((TRIM(BOTH FROM iadenedeni) <> ''::text)),
    CONSTRAINT chk_iade_odeme_tutar CHECK ((iadetutari > (0)::numeric))
);


ALTER TABLE public.iadeodemeleri OWNER TO postgres;

--
-- Name: iadeodemeleri_iadeodemeid_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public.iadeodemeleri ALTER COLUMN iadeodemeid ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public.iadeodemeleri_iadeodemeid_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: istasyonlar; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.istasyonlar (
    istasyonid integer NOT NULL,
    istasyonadi character varying(50) NOT NULL,
    istasyonturu character varying(20) NOT NULL,
    durum character varying(20) DEFAULT 'Aktif'::character varying NOT NULL,
    saatlikucret numeric(10,2) NOT NULL,
    CONSTRAINT chk_istasyon_durum CHECK (((durum)::text = ANY ((ARRAY['Aktif'::character varying, 'Bakımda'::character varying, 'Kullanım Dışı'::character varying])::text[]))),
    CONSTRAINT chk_istasyon_turu CHECK (((istasyonturu)::text = ANY ((ARRAY['Bilgisayar'::character varying, 'Konsol'::character varying])::text[]))),
    CONSTRAINT chk_istasyon_ucret CHECK ((saatlikucret >= (0)::numeric))
);


ALTER TABLE public.istasyonlar OWNER TO postgres;

--
-- Name: istasyonlar_istasyonid_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public.istasyonlar ALTER COLUMN istasyonid ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public.istasyonlar_istasyonid_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: kategoriler; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.kategoriler (
    kategoriid integer NOT NULL,
    kategoriadi character varying(50) NOT NULL,
    aciklama character varying(200),
    aktifmi boolean DEFAULT true NOT NULL
);


ALTER TABLE public.kategoriler OWNER TO postgres;

--
-- Name: kategoriler_kategoriid_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public.kategoriler ALTER COLUMN kategoriid ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public.kategoriler_kategoriid_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: konsollar; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.konsollar (
    istasyonid integer NOT NULL,
    konsolmodeli character varying(50) NOT NULL,
    kontrolcusayisi integer NOT NULL,
    ekranbilgisi character varying(100),
    CONSTRAINT chk_konsol_kontrolcu CHECK ((kontrolcusayisi > 0))
);


ALTER TABLE public.konsollar OWNER TO postgres;

--
-- Name: kullanicilar; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.kullanicilar (
    kullaniciid integer NOT NULL,
    calisanid integer NOT NULL,
    rolid integer NOT NULL,
    kullaniciadi character varying(50) NOT NULL,
    parolahash character varying(255) NOT NULL,
    aktifmi boolean DEFAULT true NOT NULL
);


ALTER TABLE public.kullanicilar OWNER TO postgres;

--
-- Name: kullanicilar_kullaniciid_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public.kullanicilar ALTER COLUMN kullaniciid ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public.kullanicilar_kullaniciid_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: musteriler; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.musteriler (
    musteriid integer NOT NULL,
    ad character varying(50) NOT NULL,
    soyad character varying(50) NOT NULL,
    telefon character varying(20),
    eposta character varying(100),
    kayittarihi timestamp without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    aktifmi boolean DEFAULT true NOT NULL,
    CONSTRAINT chk_musteri_iletisim CHECK ((((telefon IS NOT NULL) AND (TRIM(BOTH FROM telefon) <> ''::text)) OR ((eposta IS NOT NULL) AND (TRIM(BOTH FROM eposta) <> ''::text))))
);


ALTER TABLE public.musteriler OWNER TO postgres;

--
-- Name: musteriler_musteriid_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public.musteriler ALTER COLUMN musteriid ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public.musteriler_musteriid_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: odemeler; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.odemeler (
    odemeid integer NOT NULL,
    rezervasyonid integer,
    satisid integer,
    odemetutari numeric(10,2) NOT NULL,
    odemeyontemi character varying(20) NOT NULL,
    odemetarihi timestamp without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    durum character varying(20) DEFAULT 'Bekliyor'::character varying NOT NULL,
    CONSTRAINT chk_odeme_baglanti CHECK ((((rezervasyonid IS NOT NULL) AND (satisid IS NULL)) OR ((rezervasyonid IS NULL) AND (satisid IS NOT NULL)))),
    CONSTRAINT chk_odeme_durum CHECK (((durum)::text = ANY ((ARRAY['Bekliyor'::character varying, 'Tamamlandı'::character varying, 'Başarısız'::character varying, 'İade Edildi'::character varying])::text[]))),
    CONSTRAINT chk_odeme_tutar CHECK ((odemetutari >= (0)::numeric)),
    CONSTRAINT chk_odeme_yontem CHECK (((odemeyontemi)::text = ANY ((ARRAY['Nakit'::character varying, 'Kart'::character varying])::text[])))
);


ALTER TABLE public.odemeler OWNER TO postgres;

--
-- Name: odemeler_odemeid_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public.odemeler ALTER COLUMN odemeid ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public.odemeler_odemeid_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: paketler; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.paketler (
    paketid integer NOT NULL,
    paketadi character varying(50) NOT NULL,
    suresaat integer NOT NULL,
    fiyat numeric(10,2) NOT NULL,
    aktifmi boolean DEFAULT true NOT NULL,
    CONSTRAINT chk_paket_fiyat CHECK ((fiyat >= (0)::numeric)),
    CONSTRAINT chk_paket_sure CHECK ((suresaat > 0))
);


ALTER TABLE public.paketler OWNER TO postgres;

--
-- Name: paketler_paketid_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public.paketler ALTER COLUMN paketid ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public.paketler_paketid_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: rezervasyonlar; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.rezervasyonlar (
    rezervasyonid integer NOT NULL,
    musteriid integer NOT NULL,
    istasyonid integer NOT NULL,
    paketid integer NOT NULL,
    calisanid integer NOT NULL,
    baslangiczamani timestamp without time zone NOT NULL,
    bitiszamani timestamp without time zone NOT NULL,
    olusturulmazamani timestamp without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    durum character varying(20) DEFAULT 'Bekliyor'::character varying NOT NULL,
    paketfiyati numeric(10,2) NOT NULL,
    rezervasyonfiyati numeric(10,2) NOT NULL,
    CONSTRAINT chk_rezervasyon_durum CHECK (((durum)::text = ANY ((ARRAY['Bekliyor'::character varying, 'Onaylandı'::character varying, 'Tamamlandı'::character varying, 'İptal Edildi'::character varying])::text[]))),
    CONSTRAINT chk_rezervasyon_fiyat CHECK (((paketfiyati >= (0)::numeric) AND (rezervasyonfiyati >= (0)::numeric))),
    CONSTRAINT chk_rezervasyon_tarih CHECK ((bitiszamani > baslangiczamani))
);


ALTER TABLE public.rezervasyonlar OWNER TO postgres;

--
-- Name: rezervasyonlar_rezervasyonid_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public.rezervasyonlar ALTER COLUMN rezervasyonid ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public.rezervasyonlar_rezervasyonid_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: roller; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.roller (
    rolid integer NOT NULL,
    roladi character varying(30) NOT NULL,
    aciklama character varying(200)
);


ALTER TABLE public.roller OWNER TO postgres;

--
-- Name: roller_rolid_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public.roller ALTER COLUMN rolid ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public.roller_rolid_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: satisdetaylari; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.satisdetaylari (
    satisdetayid integer NOT NULL,
    satisid integer NOT NULL,
    urunid integer NOT NULL,
    miktar integer NOT NULL,
    birimfiyat numeric(10,2) NOT NULL,
    CONSTRAINT chk_satis_detay_fiyat CHECK ((birimfiyat >= (0)::numeric)),
    CONSTRAINT chk_satis_detay_miktar CHECK ((miktar > 0))
);


ALTER TABLE public.satisdetaylari OWNER TO postgres;

--
-- Name: satisdetaylari_satisdetayid_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public.satisdetaylari ALTER COLUMN satisdetayid ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public.satisdetaylari_satisdetayid_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: satislar; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.satislar (
    satisid integer NOT NULL,
    calisanid integer NOT NULL,
    musteriid integer,
    satistarihi timestamp without time zone DEFAULT CURRENT_TIMESTAMP NOT NULL,
    durum character varying(20) DEFAULT 'Bekliyor'::character varying NOT NULL,
    CONSTRAINT chk_satis_durum CHECK (((durum)::text = ANY ((ARRAY['Bekliyor'::character varying, 'Tamamlandı'::character varying, 'İptal Edildi'::character varying])::text[])))
);


ALTER TABLE public.satislar OWNER TO postgres;

--
-- Name: satislar_satisid_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public.satislar ALTER COLUMN satisid ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public.satislar_satisid_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: urunler; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.urunler (
    urunid integer NOT NULL,
    kategoriid integer NOT NULL,
    urunadi character varying(100) NOT NULL,
    satisfiyati numeric(10,2) NOT NULL,
    stokmiktari integer DEFAULT 0 NOT NULL,
    aktifmi boolean DEFAULT true NOT NULL,
    CONSTRAINT chk_urun_adi CHECK ((TRIM(BOTH FROM urunadi) <> ''::text)),
    CONSTRAINT chk_urun_fiyat CHECK ((satisfiyati >= (0)::numeric)),
    CONSTRAINT chk_urun_stok CHECK ((stokmiktari >= 0))
);


ALTER TABLE public.urunler OWNER TO postgres;

--
-- Name: urunler_urunid_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public.urunler ALTER COLUMN urunid ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public.urunler_urunid_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: uyelikler; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.uyelikler (
    uyelikid integer NOT NULL,
    musteriid integer NOT NULL,
    uyelikturuid integer NOT NULL,
    baslangictarihi date NOT NULL,
    bitistarihi date,
    durum character varying(30) DEFAULT 'Aktif'::character varying NOT NULL,
    CONSTRAINT chk_uyelik_durum CHECK (((durum)::text = ANY ((ARRAY['Aktif'::character varying, 'Süresi Dolmuş'::character varying, 'Askıya Alınmış'::character varying, 'İptal Edilmiş'::character varying])::text[]))),
    CONSTRAINT chk_uyelik_tarih CHECK (((bitistarihi IS NULL) OR (bitistarihi > baslangictarihi)))
);


ALTER TABLE public.uyelikler OWNER TO postgres;

--
-- Name: uyelikler_uyelikid_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public.uyelikler ALTER COLUMN uyelikid ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public.uyelikler_uyelikid_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: uyelikturleri; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.uyelikturleri (
    uyelikturuid integer NOT NULL,
    uyelikadi character varying(30) NOT NULL,
    aciklama character varying(200),
    aylikucret numeric(10,2) DEFAULT 0 NOT NULL,
    aktifmi boolean DEFAULT true NOT NULL,
    CONSTRAINT chk_uyelik_ucreti CHECK ((aylikucret >= (0)::numeric))
);


ALTER TABLE public.uyelikturleri OWNER TO postgres;

--
-- Name: uyelikturleri_uyelikturuid_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public.uyelikturleri ALTER COLUMN uyelikturuid ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public.uyelikturleri_uyelikturuid_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Name: vardiyalar; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.vardiyalar (
    vardiyaid integer NOT NULL,
    vardiyaadi character varying(30) NOT NULL,
    baslangicsaati time without time zone NOT NULL,
    bitissaati time without time zone NOT NULL,
    CONSTRAINT chk_vardiya_saat CHECK ((bitissaati <> baslangicsaati))
);


ALTER TABLE public.vardiyalar OWNER TO postgres;

--
-- Name: vardiyalar_vardiyaid_seq; Type: SEQUENCE; Schema: public; Owner: postgres
--

ALTER TABLE public.vardiyalar ALTER COLUMN vardiyaid ADD GENERATED ALWAYS AS IDENTITY (
    SEQUENCE NAME public.vardiyalar_vardiyaid_seq
    START WITH 1
    INCREMENT BY 1
    NO MINVALUE
    NO MAXVALUE
    CACHE 1
);


--
-- Data for Name: bakimkayitlari; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.bakimkayitlari OVERRIDING SYSTEM VALUE VALUES
	(2, 1, 3, '2026-11-20 10:00:00', '2026-11-20 12:00:00', 'Bilgisayar genel temizliği', 'Tamamlandı'),
	(3, 2, 3, '2026-11-22 11:00:00', '2026-11-22 13:00:00', 'RAM kontrolü', 'Tamamlandı'),
	(4, 4, 3, '2026-11-25 14:00:00', '2026-11-25 15:00:00', 'Konsol kontrolü', 'Tamamlandı'),
	(5, 5, 3, '2026-12-02 10:00:00', NULL, 'Kontrolcü bağlantı sorunu', 'Planlandı'),
	(1, 3, 3, '2026-12-01 09:00:00', NULL, 'Bilgisayar ekran kontrolü', 'Devam Ediyor'),
	(6, 8, 7, '2026-12-09 17:22:48.590238', NULL, 'aaaaa', 'İptal Edildi');


--
-- Data for Name: bilgisayarlar; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.bilgisayarlar VALUES
	(1, 'Intel Core i5-12400F', 16, 'RTX 3060'),
	(2, 'AMD Ryzen 5 5600', 16, 'RTX 4060'),
	(3, 'Intel Core i7-12700', 32, 'RTX 4070');


--
-- Data for Name: calisanlar; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.calisanlar OVERRIDING SYSTEM VALUE VALUES
	(1, 'Ali', 'Yıldız', '05556667788', 'Yönetici', '2025-01-10', true),
	(2, 'Can', 'Öztürk', '05557778899', 'Kasiyer', '2025-03-15', true),
	(3, 'Elif', 'Arslan', '05558889900', 'Teknik Personel', '2025-04-20', true),
	(5, 'Deniz', 'Aydın', '05550001122', 'Kasiyer', '2025-08-12', true),
	(4, 'Mert', 'Doğan', '05559990011', 'Resepsiyon', '2025-06-01', true),
	(7, 'Atena', 'Soylu', '05999999999', 'Kasiyer', '2026-12-09', true),
	(6, 'Akif', 'Aksoy', '05646464645', 'Kasiyer', '2026-12-09', true);


--
-- Data for Name: calisanvardiyalari; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.calisanvardiyalari OVERRIDING SYSTEM VALUE VALUES
	(1, 1, 1, '2026-12-03'),
	(2, 2, 2, '2026-12-03'),
	(3, 3, 3, '2026-12-03'),
	(4, 4, 4, '2026-12-03'),
	(5, 5, 5, '2026-12-03');


--
-- Data for Name: iadekayitlari; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.iadekayitlari OVERRIDING SYSTEM VALUE VALUES
	(1, 1, 2, '2026-12-03 14:31:55.543053', 1, 'Ürün hasarlı çıktı', 10.00),
	(2, 2, 2, '2026-12-03 14:31:55.543053', 1, 'Yanlış ürün verildi', 30.00),
	(3, 3, 5, '2026-12-03 14:31:55.543053', 1, 'Ürün ambalajı hasarlı', 35.00),
	(4, 4, 5, '2026-12-03 14:31:55.543053', 1, 'Müşteri üründen memnun kalmadı', 75.00),
	(5, 5, 2, '2026-12-03 14:31:55.543053', 1, 'Ürün arızalı çıktı', 750.00);


--
-- Data for Name: iadeodemeleri; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.iadeodemeleri OVERRIDING SYSTEM VALUE VALUES
	(1, 1, 2, 10.00, '2026-12-03 14:32:10.553395', 'Hasarlı ürün iadesi'),
	(2, 2, 2, 30.00, '2026-12-03 14:32:10.553395', 'Yanlış ürün iadesi'),
	(3, 3, 5, 35.00, '2026-12-03 14:32:10.553395', 'Ambalaj hasarı iadesi'),
	(4, 4, 5, 75.00, '2026-12-03 14:32:10.553395', 'Müşteri memnuniyetsizliği'),
	(5, 5, 2, 750.00, '2026-12-03 14:32:10.553395', 'Arızalı ürün iadesi');


--
-- Data for Name: istasyonlar; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.istasyonlar OVERRIDING SYSTEM VALUE VALUES
	(2, 'PC-02', 'Bilgisayar', 'Aktif', 50.00),
	(3, 'PC-03', 'Bilgisayar', 'Bakımda', 50.00),
	(4, 'Konsol-01', 'Konsol', 'Aktif', 70.00),
	(5, 'Konsol-02', 'Konsol', 'Aktif', 70.00),
	(1, 'PC-01', 'Bilgisayar', 'Aktif', 50.00),
	(8, 'PC-TEST-01', 'Bilgisayar', 'Aktif', 30.00),
	(9, 'Konsol-TEST-01', 'Konsol', 'Aktif', 80.00);


--
-- Data for Name: kategoriler; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.kategoriler OVERRIDING SYSTEM VALUE VALUES
	(1, 'İçecekler', 'Soğuk ve sıcak içecekler', true),
	(2, 'Atıştırmalıklar', 'Paketli atıştırmalık ürünler', true),
	(3, 'Yiyecekler', 'Hazır yiyecek ürünleri', true),
	(4, 'Aksesuarlar', 'Bilgisayar ve oyun aksesuarları', true),
	(5, 'Diğer', 'Diğer satış ürünleri', true),
	(7, 'Bisküviler', 'Tuzlu bisküvi', false);


--
-- Data for Name: konsollar; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.konsollar VALUES
	(4, 'PlayStation 5', 2, '4K 120Hz'),
	(5, 'Xbox Series X', 2, '4K 120Hz');


--
-- Data for Name: kullanicilar; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.kullanicilar OVERRIDING SYSTEM VALUE VALUES
	(1, 1, 1, 'admin', 'hash_admin_123', true),
	(2, 2, 2, 'can.kasiyer', 'hash_can_123', true),
	(3, 3, 3, 'elif.teknik', 'hash_elif_123', true),
	(4, 4, 4, 'mert.resepsiyon', 'hash_mert_123', true),
	(5, 5, 2, 'deniz.kasiyer', 'hash_deniz_123', true),
	(9, 7, 2, 'TEST1', 'a665a45920422f9d417e4867efdc4fb8a04a1f3fff1fa07e998e86f7f7a27ae3', false);


--
-- Data for Name: musteriler; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.musteriler OVERRIDING SYSTEM VALUE VALUES
	(2, 'Mehmet', 'Demir', '05552223344', 'mehmet@gmail.com', '2026-12-03 14:28:39.668772', true),
	(3, 'Ayşe', 'Kaya', '05553334455', 'ayse@gmail.com', '2026-12-03 14:28:39.668772', true),
	(4, 'Zeynep', 'Çelik', '05554445566', 'zeynep@gmail.com', '2026-12-03 14:28:39.668772', true),
	(5, 'Burak', 'Şahin', '05555556677', 'burak@gmail.com', '2026-12-03 14:28:39.668772', true),
	(6, 'Ali', 'Dede', '05432154321', NULL, '2026-12-03 15:00:52.947678', false),
	(7, 'Pelin', 'Kardelen', '05567896789', 'pelin@gmail.com', '2026-12-06 13:18:18.832313', false),
	(1, 'Hakim', 'Yılmaz', '05551112233', 'ahmet@gmail.com', '2026-12-03 14:28:39.668772', true),
	(8, 'Sena', 'Batı', '05988888888', NULL, '2026-12-09 16:57:14.348682', true);


--
-- Data for Name: odemeler; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.odemeler OVERRIDING SYSTEM VALUE VALUES
	(1, 1, NULL, 50.00, 'Nakit', '2026-12-03 14:31:25.212319', 'Tamamlandı'),
	(2, 2, NULL, 90.00, 'Kart', '2026-12-03 14:31:25.212319', 'Tamamlandı'),
	(3, 3, NULL, 130.00, 'Kart', '2026-12-03 14:31:25.212319', 'Bekliyor'),
	(4, NULL, 1, 50.00, 'Nakit', '2026-12-03 14:31:25.212319', 'Tamamlandı'),
	(5, NULL, 2, 70.00, 'Kart', '2026-12-03 14:31:25.212319', 'Tamamlandı'),
	(6, NULL, 6, 35.00, 'Nakit', '2026-12-09 12:21:38.412112', 'Tamamlandı');


--
-- Data for Name: paketler; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.paketler OVERRIDING SYSTEM VALUE VALUES
	(1, '1 Saatlik', 1, 60.00, true),
	(2, '2 Saatlik', 2, 110.00, true),
	(3, '3 Saatlik', 3, 150.00, true),
	(4, '5 Saatlik', 5, 230.00, true),
	(5, '10 Saatlik', 10, 400.00, true),
	(7, 'Gece Paketi', 8, 250.00, false);


--
-- Data for Name: rezervasyonlar; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.rezervasyonlar OVERRIDING SYSTEM VALUE VALUES
	(1, 1, 1, 1, 4, '2026-12-04 10:00:00', '2026-12-04 11:00:00', '2026-12-03 14:30:27.897661', 'Onaylandı', 50.00, 50.00),
	(2, 2, 2, 2, 4, '2026-12-04 12:00:00', '2026-12-04 14:00:00', '2026-12-03 14:30:27.897661', 'Onaylandı', 90.00, 90.00),
	(3, 3, 4, 3, 4, '2026-12-04 14:00:00', '2026-12-04 17:00:00', '2026-12-03 14:30:27.897661', 'Bekliyor', 130.00, 130.00),
	(5, 5, 1, 1, 4, '2026-12-05 15:00:00', '2026-12-05 16:00:00', '2026-12-03 14:30:27.897661', 'Bekliyor', 50.00, 50.00),
	(4, 4, 5, 4, 4, '2026-12-05 10:00:00', '2026-12-05 15:00:00', '2026-12-03 14:30:27.897661', 'Onaylandı', 230.00, 230.00),
	(8, 1, 9, 5, 1, '2026-12-07 18:37:53.225935', '2026-12-08 04:37:53.225935', '2026-12-07 18:38:09.803374', 'İptal Edildi', 400.00, 400.00);


--
-- Data for Name: roller; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.roller OVERRIDING SYSTEM VALUE VALUES
	(1, 'Yönetici', 'Sistem yöneticisi'),
	(2, 'Kasiyer', 'Satış ve ödeme işlemleri'),
	(3, 'Teknik Personel', 'Bilgisayar ve konsol bakımı'),
	(4, 'Salon Görevlisi', 'Salon ve istasyon işlemleri'),
	(5, 'Espor Sorumlusu', 'Espor etkinliklerinin yönetimi');


--
-- Data for Name: satisdetaylari; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.satisdetaylari OVERRIDING SYSTEM VALUE VALUES
	(1, 1, 1, 2, 10.00),
	(2, 1, 2, 1, 30.00),
	(3, 2, 3, 2, 35.00),
	(4, 3, 4, 1, 75.00),
	(5, 4, 5, 1, 750.00),
	(6, 5, 1, 3, 10.00),
	(7, 6, 3, 1, 35.00);


--
-- Data for Name: satislar; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.satislar OVERRIDING SYSTEM VALUE VALUES
	(1, 2, 1, '2026-12-03 14:30:57.800594', 'Tamamlandı'),
	(2, 2, 2, '2026-12-03 14:30:57.800594', 'Tamamlandı'),
	(3, 5, 3, '2026-12-03 14:30:57.800594', 'Tamamlandı'),
	(4, 5, 4, '2026-12-03 14:30:57.800594', 'Bekliyor'),
	(5, 2, NULL, '2026-12-03 14:30:57.800594', 'Tamamlandı'),
	(6, 2, 3, '2026-12-09 12:21:38.412112', 'Tamamlandı');


--
-- Data for Name: urunler; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.urunler OVERRIDING SYSTEM VALUE VALUES
	(1, 1, 'Su', 10.00, 100, true),
	(2, 1, 'Kola', 30.00, 80, true),
	(4, 3, 'Tost', 75.00, 30, true),
	(5, 4, 'Oyun Kulaklığı', 750.00, 10, true),
	(3, 2, 'Cips', 35.00, 49, true),
	(6, 4, 'Gözlük', 130.00, 100, false);


--
-- Data for Name: uyelikler; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.uyelikler OVERRIDING SYSTEM VALUE VALUES
	(1, 1, 1, '2026-12-01', '2027-01-01', 'Aktif'),
	(2, 2, 2, '2026-12-01', '2027-01-01', 'Aktif'),
	(3, 3, 3, '2026-12-01', '2027-01-01', 'Aktif'),
	(4, 4, 4, '2026-12-01', '2027-01-01', 'Aktif'),
	(5, 5, 5, '2026-12-01', '2027-01-01', 'Aktif'),
	(7, 8, 2, '2026-12-09', '2026-12-30', 'İptal Edilmiş');


--
-- Data for Name: uyelikturleri; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.uyelikturleri OVERRIDING SYSTEM VALUE VALUES
	(1, 'Standart', 'Standart üyelik paketi', 300.00, true),
	(2, 'Öğrenci', 'Öğrencilere özel üyelik', 200.00, true),
	(3, 'Premium', 'Premium üyelik paketi', 500.00, true),
	(4, 'VIP', 'VIP üyelik paketi', 750.00, true),
	(5, 'Günlük', 'Günlük kullanım üyeliği', 50.00, true),
	(7, 'TEST1', 'A', 15.00, false);


--
-- Data for Name: vardiyalar; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.vardiyalar OVERRIDING SYSTEM VALUE VALUES
	(1, 'Sabah', '08:00:00', '16:00:00'),
	(2, 'Akşam', '16:00:00', '00:00:00'),
	(3, 'Gece', '00:00:00', '08:00:00'),
	(4, 'Hafta Sonu Sabah', '09:00:00', '17:00:00'),
	(5, 'Hafta Sonu Akşam', '17:00:00', '01:00:00');


--
-- Name: bakimkayitlari_bakimid_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.bakimkayitlari_bakimid_seq', 6, true);


--
-- Name: calisanlar_calisanid_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.calisanlar_calisanid_seq', 7, true);


--
-- Name: calisanvardiyalari_calisanvardiyaid_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.calisanvardiyalari_calisanvardiyaid_seq', 6, true);


--
-- Name: iadekayitlari_iadeid_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.iadekayitlari_iadeid_seq', 6, true);


--
-- Name: iadeodemeleri_iadeodemeid_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.iadeodemeleri_iadeodemeid_seq', 6, true);


--
-- Name: istasyonlar_istasyonid_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.istasyonlar_istasyonid_seq', 9, true);


--
-- Name: kategoriler_kategoriid_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.kategoriler_kategoriid_seq', 7, true);


--
-- Name: kullanicilar_kullaniciid_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.kullanicilar_kullaniciid_seq', 9, true);


--
-- Name: musteriler_musteriid_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.musteriler_musteriid_seq', 8, true);


--
-- Name: odemeler_odemeid_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.odemeler_odemeid_seq', 7, true);


--
-- Name: paketler_paketid_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.paketler_paketid_seq', 8, true);


--
-- Name: rezervasyonlar_rezervasyonid_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.rezervasyonlar_rezervasyonid_seq', 8, true);


--
-- Name: roller_rolid_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.roller_rolid_seq', 5, true);


--
-- Name: satisdetaylari_satisdetayid_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.satisdetaylari_satisdetayid_seq', 7, true);


--
-- Name: satislar_satisid_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.satislar_satisid_seq', 8, true);


--
-- Name: urunler_urunid_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.urunler_urunid_seq', 6, true);


--
-- Name: uyelikler_uyelikid_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.uyelikler_uyelikid_seq', 8, true);


--
-- Name: uyelikturleri_uyelikturuid_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.uyelikturleri_uyelikturuid_seq', 7, true);


--
-- Name: vardiyalar_vardiyaid_seq; Type: SEQUENCE SET; Schema: public; Owner: postgres
--

SELECT pg_catalog.setval('public.vardiyalar_vardiyaid_seq', 6, true);


--
-- Name: bakimkayitlari bakimkayitlari_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.bakimkayitlari
    ADD CONSTRAINT bakimkayitlari_pkey PRIMARY KEY (bakimid);


--
-- Name: bilgisayarlar bilgisayarlar_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.bilgisayarlar
    ADD CONSTRAINT bilgisayarlar_pkey PRIMARY KEY (istasyonid);


--
-- Name: calisanlar calisanlar_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.calisanlar
    ADD CONSTRAINT calisanlar_pkey PRIMARY KEY (calisanid);


--
-- Name: calisanvardiyalari calisanvardiyalari_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.calisanvardiyalari
    ADD CONSTRAINT calisanvardiyalari_pkey PRIMARY KEY (calisanvardiyaid);


--
-- Name: iadekayitlari iadekayitlari_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.iadekayitlari
    ADD CONSTRAINT iadekayitlari_pkey PRIMARY KEY (iadeid);


--
-- Name: iadeodemeleri iadeodemeleri_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.iadeodemeleri
    ADD CONSTRAINT iadeodemeleri_pkey PRIMARY KEY (iadeodemeid);


--
-- Name: istasyonlar istasyonlar_istasyonadi_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.istasyonlar
    ADD CONSTRAINT istasyonlar_istasyonadi_key UNIQUE (istasyonadi);


--
-- Name: istasyonlar istasyonlar_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.istasyonlar
    ADD CONSTRAINT istasyonlar_pkey PRIMARY KEY (istasyonid);


--
-- Name: kategoriler kategoriler_kategoriadi_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.kategoriler
    ADD CONSTRAINT kategoriler_kategoriadi_key UNIQUE (kategoriadi);


--
-- Name: kategoriler kategoriler_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.kategoriler
    ADD CONSTRAINT kategoriler_pkey PRIMARY KEY (kategoriid);


--
-- Name: konsollar konsollar_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.konsollar
    ADD CONSTRAINT konsollar_pkey PRIMARY KEY (istasyonid);


--
-- Name: kullanicilar kullanicilar_calisanid_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.kullanicilar
    ADD CONSTRAINT kullanicilar_calisanid_key UNIQUE (calisanid);


--
-- Name: kullanicilar kullanicilar_kullaniciadi_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.kullanicilar
    ADD CONSTRAINT kullanicilar_kullaniciadi_key UNIQUE (kullaniciadi);


--
-- Name: kullanicilar kullanicilar_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.kullanicilar
    ADD CONSTRAINT kullanicilar_pkey PRIMARY KEY (kullaniciid);


--
-- Name: musteriler musteriler_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.musteriler
    ADD CONSTRAINT musteriler_pkey PRIMARY KEY (musteriid);


--
-- Name: odemeler odemeler_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.odemeler
    ADD CONSTRAINT odemeler_pkey PRIMARY KEY (odemeid);


--
-- Name: paketler paketler_paketadi_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.paketler
    ADD CONSTRAINT paketler_paketadi_key UNIQUE (paketadi);


--
-- Name: paketler paketler_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.paketler
    ADD CONSTRAINT paketler_pkey PRIMARY KEY (paketid);


--
-- Name: rezervasyonlar rezervasyonlar_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.rezervasyonlar
    ADD CONSTRAINT rezervasyonlar_pkey PRIMARY KEY (rezervasyonid);


--
-- Name: roller roller_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.roller
    ADD CONSTRAINT roller_pkey PRIMARY KEY (rolid);


--
-- Name: roller roller_roladi_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.roller
    ADD CONSTRAINT roller_roladi_key UNIQUE (roladi);


--
-- Name: satisdetaylari satisdetaylari_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.satisdetaylari
    ADD CONSTRAINT satisdetaylari_pkey PRIMARY KEY (satisdetayid);


--
-- Name: satislar satislar_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.satislar
    ADD CONSTRAINT satislar_pkey PRIMARY KEY (satisid);


--
-- Name: calisanvardiyalari uq_calisan_vardiya; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.calisanvardiyalari
    ADD CONSTRAINT uq_calisan_vardiya UNIQUE (calisanid, vardiyaid, tarih);


--
-- Name: urunler urunler_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.urunler
    ADD CONSTRAINT urunler_pkey PRIMARY KEY (urunid);


--
-- Name: uyelikler uyelikler_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.uyelikler
    ADD CONSTRAINT uyelikler_pkey PRIMARY KEY (uyelikid);


--
-- Name: uyelikturleri uyelikturleri_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.uyelikturleri
    ADD CONSTRAINT uyelikturleri_pkey PRIMARY KEY (uyelikturuid);


--
-- Name: uyelikturleri uyelikturleri_uyelikadi_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.uyelikturleri
    ADD CONSTRAINT uyelikturleri_uyelikadi_key UNIQUE (uyelikadi);


--
-- Name: vardiyalar vardiyalar_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.vardiyalar
    ADD CONSTRAINT vardiyalar_pkey PRIMARY KEY (vardiyaid);


--
-- Name: vardiyalar vardiyalar_vardiyaadi_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.vardiyalar
    ADD CONSTRAINT vardiyalar_vardiyaadi_key UNIQUE (vardiyaadi);


--
-- Name: uq_musteri_aktif_uyelik; Type: INDEX; Schema: public; Owner: postgres
--

CREATE UNIQUE INDEX uq_musteri_aktif_uyelik ON public.uyelikler USING btree (musteriid) WHERE ((durum)::text = 'Aktif'::text);


--
-- Name: satislar trg_aktif_calisan_kontrol; Type: TRIGGER; Schema: public; Owner: postgres
--

CREATE TRIGGER trg_aktif_calisan_kontrol BEFORE INSERT ON public.satislar FOR EACH ROW EXECUTE FUNCTION public.aktifcalisankontrol();


--
-- Name: rezervasyonlar trg_istasyon_durum_kontrol; Type: TRIGGER; Schema: public; Owner: postgres
--

CREATE TRIGGER trg_istasyon_durum_kontrol BEFORE INSERT ON public.rezervasyonlar FOR EACH ROW EXECUTE FUNCTION public.istasyondurumunukontrolet();


--
-- Name: musteriler trg_kayit_tarihini_koru; Type: TRIGGER; Schema: public; Owner: postgres
--

CREATE TRIGGER trg_kayit_tarihini_koru BEFORE UPDATE ON public.musteriler FOR EACH ROW EXECUTE FUNCTION public.kayittarihinikoru();


--
-- Name: urunler trg_negatif_stok_engelle; Type: TRIGGER; Schema: public; Owner: postgres
--

CREATE TRIGGER trg_negatif_stok_engelle BEFORE INSERT OR UPDATE ON public.urunler FOR EACH ROW EXECUTE FUNCTION public.negatifstokengelle();


--
-- Name: bakimkayitlari fk_bakim_calisan; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.bakimkayitlari
    ADD CONSTRAINT fk_bakim_calisan FOREIGN KEY (calisanid) REFERENCES public.calisanlar(calisanid);


--
-- Name: bakimkayitlari fk_bakim_istasyon; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.bakimkayitlari
    ADD CONSTRAINT fk_bakim_istasyon FOREIGN KEY (istasyonid) REFERENCES public.istasyonlar(istasyonid) ON DELETE CASCADE;


--
-- Name: bilgisayarlar fk_bilgisayar_istasyon; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.bilgisayarlar
    ADD CONSTRAINT fk_bilgisayar_istasyon FOREIGN KEY (istasyonid) REFERENCES public.istasyonlar(istasyonid) ON DELETE CASCADE;


--
-- Name: calisanvardiyalari fk_calisan_vardiya_calisan; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.calisanvardiyalari
    ADD CONSTRAINT fk_calisan_vardiya_calisan FOREIGN KEY (calisanid) REFERENCES public.calisanlar(calisanid);


--
-- Name: calisanvardiyalari fk_calisan_vardiya_vardiya; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.calisanvardiyalari
    ADD CONSTRAINT fk_calisan_vardiya_vardiya FOREIGN KEY (vardiyaid) REFERENCES public.vardiyalar(vardiyaid);


--
-- Name: iadekayitlari fk_iade_calisan; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.iadekayitlari
    ADD CONSTRAINT fk_iade_calisan FOREIGN KEY (calisanid) REFERENCES public.calisanlar(calisanid);


--
-- Name: iadeodemeleri fk_iade_odeme; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.iadeodemeleri
    ADD CONSTRAINT fk_iade_odeme FOREIGN KEY (odemeid) REFERENCES public.odemeler(odemeid) ON DELETE CASCADE;


--
-- Name: iadeodemeleri fk_iade_odeme_calisan; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.iadeodemeleri
    ADD CONSTRAINT fk_iade_odeme_calisan FOREIGN KEY (calisanid) REFERENCES public.calisanlar(calisanid);


--
-- Name: iadekayitlari fk_iade_satis_detay; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.iadekayitlari
    ADD CONSTRAINT fk_iade_satis_detay FOREIGN KEY (satisdetayid) REFERENCES public.satisdetaylari(satisdetayid);


--
-- Name: konsollar fk_konsol_istasyon; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.konsollar
    ADD CONSTRAINT fk_konsol_istasyon FOREIGN KEY (istasyonid) REFERENCES public.istasyonlar(istasyonid) ON DELETE CASCADE;


--
-- Name: kullanicilar fk_kullanici_calisan; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.kullanicilar
    ADD CONSTRAINT fk_kullanici_calisan FOREIGN KEY (calisanid) REFERENCES public.calisanlar(calisanid);


--
-- Name: kullanicilar fk_kullanici_rol; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.kullanicilar
    ADD CONSTRAINT fk_kullanici_rol FOREIGN KEY (rolid) REFERENCES public.roller(rolid);


--
-- Name: odemeler fk_odeme_rezervasyon; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.odemeler
    ADD CONSTRAINT fk_odeme_rezervasyon FOREIGN KEY (rezervasyonid) REFERENCES public.rezervasyonlar(rezervasyonid) ON DELETE CASCADE;


--
-- Name: odemeler fk_odeme_satis; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.odemeler
    ADD CONSTRAINT fk_odeme_satis FOREIGN KEY (satisid) REFERENCES public.satislar(satisid);


--
-- Name: rezervasyonlar fk_rezervasyon_calisan; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.rezervasyonlar
    ADD CONSTRAINT fk_rezervasyon_calisan FOREIGN KEY (calisanid) REFERENCES public.calisanlar(calisanid);


--
-- Name: rezervasyonlar fk_rezervasyon_istasyon; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.rezervasyonlar
    ADD CONSTRAINT fk_rezervasyon_istasyon FOREIGN KEY (istasyonid) REFERENCES public.istasyonlar(istasyonid) ON DELETE CASCADE;


--
-- Name: rezervasyonlar fk_rezervasyon_musteri; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.rezervasyonlar
    ADD CONSTRAINT fk_rezervasyon_musteri FOREIGN KEY (musteriid) REFERENCES public.musteriler(musteriid);


--
-- Name: rezervasyonlar fk_rezervasyon_paket; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.rezervasyonlar
    ADD CONSTRAINT fk_rezervasyon_paket FOREIGN KEY (paketid) REFERENCES public.paketler(paketid);


--
-- Name: satislar fk_satis_calisan; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.satislar
    ADD CONSTRAINT fk_satis_calisan FOREIGN KEY (calisanid) REFERENCES public.calisanlar(calisanid);


--
-- Name: satisdetaylari fk_satis_detay_satis; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.satisdetaylari
    ADD CONSTRAINT fk_satis_detay_satis FOREIGN KEY (satisid) REFERENCES public.satislar(satisid);


--
-- Name: satisdetaylari fk_satis_detay_urun; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.satisdetaylari
    ADD CONSTRAINT fk_satis_detay_urun FOREIGN KEY (urunid) REFERENCES public.urunler(urunid);


--
-- Name: satislar fk_satis_musteri; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.satislar
    ADD CONSTRAINT fk_satis_musteri FOREIGN KEY (musteriid) REFERENCES public.musteriler(musteriid);


--
-- Name: urunler fk_urun_kategori; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.urunler
    ADD CONSTRAINT fk_urun_kategori FOREIGN KEY (kategoriid) REFERENCES public.kategoriler(kategoriid);


--
-- Name: uyelikler fk_uyelik_musteri; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.uyelikler
    ADD CONSTRAINT fk_uyelik_musteri FOREIGN KEY (musteriid) REFERENCES public.musteriler(musteriid);


--
-- Name: uyelikler fk_uyelik_turu; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.uyelikler
    ADD CONSTRAINT fk_uyelik_turu FOREIGN KEY (uyelikturuid) REFERENCES public.uyelikturleri(uyelikturuid);


--
-- PostgreSQL database dump complete
--

\unrestrict JJWagPQNbjgWIdi8AGAirlbkFL19fh0YTgvXapEq0zpWAl9tsz19VCZR8qLIdq9

