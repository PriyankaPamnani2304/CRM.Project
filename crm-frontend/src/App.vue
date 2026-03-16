<template>
  <div>
    <navbar></navbar>
    <div id="app">
     <p v-if="$store.state.loadingUser">Restoring user session...</p>
    <router-view v-else/>
    </div>
  </div>
</template>
<script>
import axios from 'axios';
import Navbar from './components/NavbarView.vue';
export default {
  components: { Navbar },
  

  created() {
    this.initializeAuth();
  },

  methods: {
    async initializeAuth() {
  const token = localStorage.getItem("token");

  if (!token) {
      console.log("No token found")
    this.$store.commit("stopLoadingUser");
    console.log("Stopped loading")
    return;
  }

  this.$store.commit("startLoadingUser");

  try {
    const response = await axios.get(
      "https://localhost:7053/api/auth/me",
      {
        headers: {
          Authorization: `Bearer ${token}`
        }
      }
    );

    this.$store.commit("setUser", response.data);
    
    this.$store.commit("stopLoadingUser");

  } catch (error) {
    localStorage.removeItem("token");
    this.$store.commit("logout");
    this.$router.push("/login");
    this.$store.commit("stopLoadingUser");
  } 
}
  }
};
</script>
