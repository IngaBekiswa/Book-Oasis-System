<script>
function togglePassword() {
    // Get the password textbox and the button
    var pwd = document.getElementById('<%= txtPassword.ClientID %>');
    var btn = document.getElementById('<%= btnToggle.ClientID %>');

    // Toggle between password and text
    if (pwd.type === "password") {
        pwd.type = "text";      // show password
        btn.value = "Hide";     // change button text
    } else {
        pwd.type = "password";  // hide password
        btn.value = "Show";
    }
}
</script>
