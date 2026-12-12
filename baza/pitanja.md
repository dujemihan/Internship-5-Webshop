## Pitanja

1. Što je indeks i kako ubrzava upit? Navedite dva stupca u svojoj bazi na koja biste stavili indeks i objasnite zašto baš na njih.
Indeks je struktura koja ubrzava upite tako da ubrzava skeniranje određenih stupaca u bazi. U svojoj bi bazi stavio indekse na order_product(price_per_unit, count) jer se skoro svi queryevi vrte oko bar jednog od tih stupaca.
2. Objasnite kardinalnost na primjeru iz svoje baze. Na kojem stupcu indeks ima smisla, a na kojem (npr. status narudžbe) često ne pomaže i zašto?
Kardinalnost označava koliko su jedinstveni podaci u jednom stupcu neke tablice. Postoje 3 razine: visoka (najčešće ID-jevi, adrese e-pošte, ...), srednja (osobna imena) te niska (uglavnom razni enumi ili Booleove vrijednosti).
Na konkretnom primjeru tablice `product`, visoku kardinalnost imaju `(id, description)`, srednju imaju `(name, brand)`, a nisku svi ostali stupci.
Indeks najviše pomaže na stupcima visoke kardinalnosti relativno malog tipa podatka (što isključuje npr. `text`) koji se često koriste u filtriranju redaka.
3. Čemu služi EXPLAIN ANALYZE? Što znači Seq Scan, a što Index Scan u planu izvršavanja i kako po planu vidite da je indeks stvarno pomogao?
EXPLAIN nam pokazuje odabrani plan izvršavanja upita, dok ga ANALYZE ujedno i izvrši te pokazuje određene statistike o svakom koraku. Seq Scan označava izravnu pretragu po retcima tablice, dok Index Scan označava uporabu indeksa za tu potragu. Očito je da je indeks pomogao ako se pojavi bar jedan Index Scan u analizi odabranog upita.
4. Zašto ne bi dodali indexe na sve stupce, je li bi to ubrzalo rad cijele baze? Što se događa s INSERT i UPDATE operacijama kad tablica ima puno indeksa?
To bi zapravo usporilo dodavanje i mijenjanje redaka jer bi pri svakoj promjeni bilo potrebno ažurirati i bar jedan indeks. Osim toga, svaki indeks zauzima dodatan diskovni prostor.
5. Što je transakcija? Navedite konkretan primjer u ovom webshopu gdje je transakcija obavezna.
Transakcija je atomski skup operacija nad bazom, što znači da će se primijeniti ili sve promjene u transakciji ili nijedna. Ovdje bi transakcija bila potrebna npr. pri dodavanju narudžbe, tj. da ne nastane narudžba kojoj nedostaje jedna ili više stavki.
6. Čemu služe VACUUM i autovacuum i zašto uopće nastaju „mrtvi“ redci u bazi?
VACUUM čisti mrtve retke iz baze, dok autovacuum automatizira izvršavanje te naredbe. Mrtvi retci nastaju npr. zato što DELETE slično datotečnim sustavima ne uništava redak odmah, već samo briše reference na njega.

## Upit 1

```sql
select p.name, p.brand,
(select count(*) from order_product op
where op.product_id = p.id) as broj_prodaja
from product p
order by broj_prodaja desc;
```

Upit je brži jer je izravna usporedba datuma brža od izvlačenja godine te usporedbe iste. Optimizirani upit se izvrši za oko 250 us, a originalni u prosjeku za oko 400 us.

## Upit 2

```sql
select p.name, p.brand, count(p.id) as broj_prodaja
from product p
inner join order_product op on op.product_id = p.id
group by p.id, p.name
order by broj_prodaja desc;
```

Podupit je zamijenjen bržim `join`om. Optimizirana verzija se izvrši za 2-4 ms, dok originalu treba minimalno 200 ms (a često i oko 350).

