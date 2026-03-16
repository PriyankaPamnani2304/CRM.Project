<template>
  <button
    class="btn btn-primary"
    :type="type"
     @click="handleClick"
  >
    <slot></slot>
  </button>
</template>

<script>
export default {
  
  props: {
    type: {
      type: String,
      default: "button"
    }
  },
   methods: {
    handleClick(event) {
      this.$emit("click", event);
    }
  }
}
</script>