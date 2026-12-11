create type category as enum ('electronics', 'peripherals', 'software', 'other');
create type status as enum ('processing', 'shipped', 'delivered', 'cancelled');

create table customer (
	id bigint generated always as identity primary key,
	name varchar(50) not null,
	surname varchar(50) not null,
	email varchar(50) not null,
	address varchar(100) not null,
	unique (email)
);

create table product (
	id bigint generated always as identity primary key,
	name text not null,
	brand text not null,
	description text,
	category category not null default 'other',
	count int not null check(count > 0),
	price decimal(10, 2) not null check(price > 0),
	unique (brand, name)
);

create table shop_order (
	id bigint generated always as identity primary key,
	customer_id bigint not null,
	created_on timestamp not null default now(),
	status status not null default 'processing'
);

create table order_product (
	order_id bigint not null,
	product_id bigint not null,
	price_per_unit decimal(10, 2) not null,
	count int not null,
	foreign key (order_id) references shop_order(id),
	foreign key (product_id) references product(id),
	primary key (order_id, product_id)
);

create or replace function subtract_count_fn ()
returns trigger
as $$
begin
	update product
	set count = count - new.count
	where product.id = new.product_id;

	return new;
end;
$$ language plpgsql;

create or replace trigger subtract_count
before insert on order_product
for each row
execute function subtract_count_fn ();
