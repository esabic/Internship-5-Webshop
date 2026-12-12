CREATE TABLE Customer(
	id SERIAL PRIMARY KEY,
	name VARCHAR(100) NOT NULL,
	surname VARCHAR(100) NOT NULL,
	email VARCHAR(500) NOT NULL UNIQUE
);

CREATE TABLE Orders(
	id SERIAL PRIMARY KEY,
	customer_id INT NOT NULL REFERENCES Customer(id),
	buy_date DATE NOT NULL,
	status VARCHAR(20) NOT NULL DEFAULT 'In progress'
			CHECK(status IN ('In progress', 'Shipped', 'Delivered', 'Cancelled'))
);

CREATE TABLE Product(
	id SERIAL PRIMARY KEY,
	name VARCHAR(100) NOT NULL,
	category VARCHAR(20) NOT NULL 
			CHECK(category IN ('Electronics', 'Peripherals', 'Software', 'Other')),
	price NUMERIC(10,2) NOT NULL CHECK (price > 0),
	stock_quantity INT NOT NULL CHECK (stock_quantity >= 0)
);

CREATE TABLE Product_order(
	id SERIAL PRIMARY KEY,
	product_id INT NOT NULL REFERENCES Product(id),
	order_id INT NOT NULL REFERENCES Orders(id),
	quantity INT NOT NULL CHECK (quantity > 0),
	total_price NUMERIC(10,2) NOT NULL CHECK (total_price > 0),
	UNIQUE(product_id,order_id)
	
);