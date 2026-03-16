<template>
  <div class="auth-wrapper">
    <div class="container">
      <div class="row justify-content-center align-items-center min-vh-100">
        <div class="col-12 col-sm-10 col-md-6 col-lg-4">
          <div class="card card-padding">
            <h3 class="text-center mb-4 fw-semibold">Login</h3>
            
            <form @submit.prevent="loginUser">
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

              <BaseButton type="submit" class="w-100 mt-3"> Login </BaseButton>
              
            </form>
            <div class="text-center mt-3 small">
              New user?
              <router-link to="/register" class="text-primary fw-semibold">
                Register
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
      email: "",
      password: "",
      errors: {
        email: [],
        password: [],
      },
    };
  },
  
  watch: {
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

      this.errors.email = [];
      this.errors.password = [];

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
      return !this.errors.email.length && !this.errors.password.length;
    },
    async loginUser() {
      if (!this.validateForm()) {
        console.log("Validation failed", this.errors);
        return; // stop API call
      }

      try {
        const response = await api.post(
          "/auth/login",
          {
            email: this.email,
            password: this.password,
          },
        );

        const user = response.data.user;
        const token = response.data.token;

        
        setTimeout(() => {
          localStorage.setItem("token", token);
          this.$store.commit("setToken", token);
          this.$store.commit("setUser", user);

          this.$router.replace("/dashboard");
        }, 1500);
        sessionStorage.setItem("justLoggedIn", "true");

        this.errors.email = [];
        this.errors.password = [];
      } catch (err) {
        if (err.response) {
          if (err.response.status == 401) {
           this.$toast.error("Invalid email or password!");
          } else if (err.response.data.errors) {
            // Field errors
            Object.keys(err.response.data.errors).forEach((key) => {
              this.errors[key] = err.response.data.errors[key.toLowerCase()]; // lowercase to match data keys
            });
          } else {
            this.$toast.error("An unexpected error occcured!");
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
