<template>
  <div class="auth-wrapper">
    <div class="container">
      <div class="row justify-content-center align-items-center min-vh-100">
        <div class="col-12 col-sm-10 col-md-6 col-lg-4">
          <div class="card card-padding">
            <h3 class="text-center mb-4 fw-semibold">Create Account</h3>

            <form @submit.prevent="register">
              <BaseInput
                label="Name"
                type="text"
                v-model="name"
                :customClass="{
                  'is-invalid': errors.name.length,
                }"
              />
              <div
                v-for="err in errors.name"
                :key="err"
                class="text-danger small"
              >
                {{ err }}
              </div>

              <BaseInput
                label="Email"
                type="email"
                v-model="email"
                :customClass="{
                  'is-invalid': errors.email.length,
                }"
              />
              <div
                v-for="err in errors.email"
                :key="err"
                class="text-danger small"
              >
                {{ err }}
              </div>

              <BaseInput
                label="Password"
                type="password"
                v-model="password"
                :customClass="{
                  'is-invalid': errors.password.length,
                }"
              />
              <div
                v-for="err in errors.password"
                :key="err"
                class="text-danger small"
              >
                {{ err }}
              </div>

              <BaseButton type="submit" class="w-100 mt-3">
                Register
              </BaseButton>
            </form>

            <div class="text-center mt-3 small">
              Already registered?
              <router-link to="/login" class="text-primary fw-semibold">
                Login
              </router-link>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import BaseButton from "@/components/BaseButton.vue";
import BaseInput from "@/components/BaseInput.vue";
import api from "@/services/api";
export default {
  components: {
    BaseInput,
    BaseButton,
  },
  data() {
    return {
      name: "",
      email: "",
      password: "",

      errors: {
        name: [],
        email: [],
        password: [],
      },
    };
  },
  mounted() {
    const user = this.$store.state?.user;
    if (user) {
      this.$router.push("/dashboard");
    }
  },
  watch: {
    name() {
      this.errors.name = [];
    },
    email() {
      this.errors.email = [];
    },
    password() {
      this.errors.password = [];
    },
  },
  methods: {
    validateForm() {
      // Clear previous errors
      this.errors.name = [];
      this.errors.email = [];
      this.errors.password = [];

      // Name validation
      if (!this.name.trim()) {
        this.errors.name.push("Name is required.");
      }

      // Email validation
      if (!this.email.trim()) {
        this.errors.email.push("Email is required.");
      } else if (!/^\S+@\S+\.\S+$/.test(this.email)) {
        this.errors.email.push("Invalid email format.");
      }

      // Password validation
      if (!this.password) {
        this.errors.password.push("Password is required.");
      } else if (this.password.length < 6) {
        this.errors.password.push("Password must be at least 6 characters.");
      }

      // Return true if no errors
      return (
        !this.errors.name.length &&
        !this.errors.email.length &&
        !this.errors.password.length
      );
    },
    async register() {
      console.log("Register method triggered");

      // Frontend validation first
      if (!this.validateForm()) {
        console.log("Validation failed", this.errors);
        return; // stop API call
      }

      try {
        const response = await api.post("/auth/register", {
          name: this.name,
          email: this.email,
          password: this.password,
        });

        this.$toast.success(response.data.message);

        this.errors.name = [];
        this.errors.email = [];
        this.errors.password = [];
        setTimeout(() => {
          this.$router.push("/login");
        }, 3000);
      } catch (err) {
        if (err.response) {
          const backendErrors = err.response.data.errors;
          const backendMessage = err.response.data.message;

          // Map backend field errors to errors object
          if (backendErrors) {
            Object.keys(backendErrors).forEach((key) => {
              this.errors[key.toLowerCase()] = backendErrors[key]; // array of errors from backend
            });
          }

          // Special case: email already exists
          if (backendMessage === "Email already exists!") {
            this.$toast.error("Email already exists!");
          }
        } else {
          this.$toast.error("Server is unreachable!");
        }
      }
    },
  },
};
</script>
<style scoped>
.auth-wrapper {
  min-height: 100vh;
  background: linear-gradient(180deg, #eef2f7 0%, #f8fafc 100%);
}

.card {
  width: 100%;
  max-width: 420px;
  padding: 2.5rem;
  box-shadow: 0 10px 25px rgba(0, 0, 0, 0.08);
  transition: 0.3s ease;
}
.card:hover {
  transform: translateY(-2px);
}
</style>
