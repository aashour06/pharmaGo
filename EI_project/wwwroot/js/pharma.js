
document.addEventListener("DOMContentLoaded", function () {

    const searchInput = document.getElementById("productSearch");
    const sortSelect = document.getElementById("sortProducts");
    const productGrid = document.getElementById("productsGrid");
    const productTotal = document.getElementById("productTotal");
    const emptyState = document.getElementById("emptyState");
    const cartCount = document.getElementById("cartCount");

    const products = Array.from(
        productGrid.querySelectorAll(".product-card")
    );

    let activeCategory = "all";
    let cartItems = 0;

    function filterProducts() {

        const searchTerm = searchInput.value.toLowerCase().trim();

        let filteredProducts = products.filter(product => {

            const name = product.dataset.name.toLowerCase();
            const category = product.dataset.category;

            const matchesSearch = name.includes(searchTerm);

            const matchesCategory =
                activeCategory === "all" ||
                category === activeCategory;

            return matchesSearch && matchesCategory;
        });

        // Sorting
        if (sortSelect.value === "low") {
            filteredProducts.sort(
                (a, b) => Number(a.dataset.price) - Number(b.dataset.price)
            );
        }

        if (sortSelect.value === "high") {
            filteredProducts.sort(
                (a, b) => Number(b.dataset.price) - Number(a.dataset.price)
            );
        }

        // Hide all products first
        products.forEach(product => {
            product.style.display = "none";
        });

        // Show matching products
        filteredProducts.forEach(product => {
            product.style.display = "";
            productGrid.appendChild(product);
        });

        productTotal.textContent =
            `${filteredProducts.length} Products`;

        emptyState.hidden = filteredProducts.length !== 0;
    }

    // Category filtering
    document.querySelectorAll(".category-card").forEach(button => {

        button.addEventListener("click", function () {

            document.querySelectorAll(".category-card")
                .forEach(item => item.classList.remove("selected"));

            this.classList.add("selected");

            activeCategory = this.dataset.filter;

            filterProducts();
        });
    });

    // Search
    searchInput.addEventListener("input", filterProducts);

    // Sorting
    sortSelect.addEventListener("change", filterProducts);

    // Add to cart
    document.querySelectorAll(".add-cart").forEach(button => {

        button.addEventListener("click", function () {

            cartItems++;

            cartCount.textContent = cartItems;

            const originalText = this.textContent;

            this.textContent = "✓";

            this.style.background = "#123b50";

            setTimeout(() => {
                this.textContent = originalText;
                this.style.background = "";
            }, 700);

        });
    });

    // Cart button
    document.getElementById("cartButton")
        .addEventListener("click", function () {

            alert(`You have ${cartItems} items in your cart.`);

        });

    // Initial rendering
    filterProducts();

});
