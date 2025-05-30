create procedure kaydet
@ad varchar(50),
@soyad varchar(50),
@tc char(11),
@tel char(11),
@yas smallint,
@cins varchar(11),
@sikayet varchar(200),
@tarih date,
@durum int,
@bolum int,
@ex bit
as
begin
insert into tbl_HastaBilgi(hAd,hSoyad,hTC,hTel,hYas,hCinsiyet,hSikayet,kTarih,hDurum,hBolum,hExMi)
values(@ad,@soyad,@tc,@tel,@yas,@cins,@sikayet,@tarih,@durum,@bolum,@ex)
end

create procedure sil
@id int
as
begin
delete from tbl_HastaBilgi where hID=@id
end

create procedure guncelle
@id int,
@ad varchar(50),
@soyad varchar(50),
@tc char(11),
@tel char(11),
@yas smallint,
@cins varchar(11),
@sikayet varchar(200),
@tarih date,
@durum int,
@bolum int,
@ex bit
as
begin
update tbl_HastaBilgi
SET
hAd=@ad,hSoyad=@soyad,hTC=@tc,hTel=@tarih,hYas=@yas,hCinsiyet=@cins,hSikayet=@sikayet,
kTarih=@tarih,hDurum=@durum,hBolum=@bolum,hExMi=@ex where hID=@id 
end

select count(*) from tbl_HastaBilgi
select avg(hYas)  from tbl_HastaBilgi
select count (*) from tbl_HastaBilgi where hCinsiyet='Erkek'
select count (*) from tbl_HastaBilgi where hCinsiyet='Kadýn'
select count (*) from tbl_HastaBilgi where hExMi=1