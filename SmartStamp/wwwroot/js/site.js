console.log("JS LOADED 🔥");

// ✅ SAFE FUNCTION
function getValue(id) {
    const el = document.getElementById(id);
    return el ? el.value : "";
}

// ✅ SAVE ORDER (ONLY ORDER PAGE)
function saveOrderLocal() {

    if (!document.getElementById("mobile")) {
        console.log("Not Order Page → skip");
        return;
    }

    const orderData = {
        customerName: getValue("name"),
        mobile: getValue("mobile"),
        address: getValue("address"),
        quantity: parseInt(getValue("quantity")) || 1
    };

    console.log("Saving Order:", orderData);

    localStorage.setItem("orderData", JSON.stringify(orderData));

    window.location.href = "/Receipt";
}